using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
#if ANDROID
using Android.App;
using Android.Content;
using Android.Net;
using Android.OS;
using Android.Provider;
using Java.IO;
#else
using Foundation;
using Photos;
using UIKit;
#endif
using Microsoft.Maui.ApplicationModel;

namespace ALHProMobile.Services;

public static class GallerySaver
{
	public readonly record struct SaveResult(string Path, bool InGallery);

	public static async Task<SaveResult> SaveImageAsync(string path, string name)
	{
		await PrepareAsync();
#if ANDROID
		return await Task.Run(() => SaveAndroidAsync(path, name, false, CancellationToken.None));
#else
		return await Task.Run(() => SaveIosAsync(path, name, false, CancellationToken.None));
#endif
	}

	public static async Task PrepareAsync()
	{
#if ANDROID
		if (!OperatingSystem.IsAndroidVersionAtLeast(29)) await TryRequestStoragePermission();
#else
		await Task.CompletedTask;
#endif
	}

	internal static async Task<string> SaveBatchAsync(List<string> results, bool video, CancellationToken ct)
	{
		int outside = 0;
		string dir = "";
		string ts = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
		for (int j = 0; j < results.Count; j++)
		{
			ct.ThrowIfCancellationRequested();
			string status = $"正在保存 {j + 1}/{results.Count} 到相册";
			JobMetrics.Stage(status);
			JobHost.Report(99, status);
			string name = $"ALHPro_{ts}_{j+1:00}" + Path.GetExtension(results[j]);
#if ANDROID
			var result = await SaveAndroidAsync(results[j], name, video, ct).ConfigureAwait(false);
#else
			var result = await SaveIosAsync(results[j], name, video, ct).ConfigureAwait(false);
#endif
			if (!result.InGallery) { outside++; dir = Path.GetDirectoryName(result.Path); }
		}
		return outside == 0 ? "已保存到手机相册" : $"其中 {outside} 个已保存至应用目录\n{dir}";
	}

	private static async Task CopyFileAsync(string src, string path, CancellationToken ct)
	{
		ct.ThrowIfCancellationRequested();
		using var input = System.IO.File.OpenRead(src);
		var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
		try { using (output) await BatchLifetime.CopyAsync(input, output, ct, JobMetrics.Saved, JobPause.Wait).ConfigureAwait(false); }
		catch { try { System.IO.File.Delete(path); } catch { } throw; }
	}

#if ANDROID
	private static async Task<SaveResult> SaveAndroidAsync(string srcPath, string displayName, bool video, CancellationToken ct)
	{
		ct.ThrowIfCancellationRequested();
		Context context = Android.App.Application.Context;
		if (OperatingSystem.IsAndroidVersionAtLeast(29))
		{
			try
			{
				Android.Net.Uri uri = (video ? MediaStore.Video.Media.ExternalContentUri : MediaStore.Images.Media.ExternalContentUri);
				using ContentValues contentValues = new ContentValues();
				contentValues.Put("_display_name", displayName);
				contentValues.Put("mime_type", MimeOf(displayName));
				contentValues.Put("relative_path", video ? "Movies/ALH Pro" : "Pictures/ALH Pro");
				contentValues.Put("is_pending", 1);
				Android.Net.Uri uri2 = context.ContentResolver.Insert(uri, contentValues);
				if (uri2 == null)
				{
					throw new InvalidOperationException("MediaStore 插入失败");
				}
				try
				{
					using FileStream input = System.IO.File.OpenRead(srcPath);
					using Stream output = context.ContentResolver.OpenOutputStream(uri2) ?? throw new InvalidOperationException("无法打开输出流");
					await BatchLifetime.CopyAsync(input, output, ct, JobMetrics.Saved, JobPause.Wait).ConfigureAwait(false);
				}
				catch
				{
					try
					{
						context.ContentResolver.Delete(uri2, null, null);
					}
					catch
					{
					}
					throw;
				}
				try
				{
					ct.ThrowIfCancellationRequested();
					using ContentValues contentValues2 = new ContentValues();
					contentValues2.Put("is_pending", 0);
					if (context.ContentResolver.Update(uri2, contentValues2, null, null) != 1)
						throw new System.IO.IOException("相册未确认发布");
				}
				catch
				{
					try { context.ContentResolver.Delete(uri2, null, null); } catch { }
					throw;
				}
				return new SaveResult(uri2.ToString(), InGallery: true);
			}
			catch (Exception ex2) when (ex2 is not System.OperationCanceledException && !ct.IsCancellationRequested)
			{
				AppDebug.Log("⚠ MediaStore 保存失败,退回应用私有目录: " + ex2.GetType().Name + ": " + ex2.Message.Split('\n')[0]);
			}
		}
		else
		{
			Java.IO.File externalStoragePublicDirectory = Android.OS.Environment.GetExternalStoragePublicDirectory(video ? Android.OS.Environment.DirectoryMovies : Android.OS.Environment.DirectoryPictures);
			Java.IO.File sub = new Java.IO.File(externalStoragePublicDirectory, "ALH Pro");
			bool flag = await Permissions.CheckStatusAsync<Permissions.StorageWrite>() == PermissionStatus.Granted;
			if (flag && (sub.Exists() || sub.Mkdirs()))
			{
				Java.IO.File file = new Java.IO.File(sub, UniqueName(sub, displayName));
				try
				{
					await CopyFileAsync(srcPath, file.AbsolutePath, ct).ConfigureAwait(false);
					Intent intent = new Intent("android.intent.action.MEDIA_SCANNER_SCAN_FILE");
					intent.SetData(Android.Net.Uri.FromFile(file));
					context.SendBroadcast(intent);
					return new SaveResult(file.AbsolutePath, InGallery: true);
				}
				catch (Exception ex3) when (ex3 is not System.OperationCanceledException && !ct.IsCancellationRequested)
				{
					AppDebug.Log("⚠ 写公共相册目录失败,退回应用私有目录: " + ex3.GetType().Name + ": " + ex3.Message.Split('\n')[0]);
				}
			}
			else if (!flag)
			{
				AppDebug.Log("⚠ 未授予存储权限:改为保存至应用私有外部目录(文件管理器可见,无需权限)");
			}
		}
		Java.IO.File file2 = new Java.IO.File(context.GetExternalFilesDir(video ? Android.OS.Environment.DirectoryMovies : Android.OS.Environment.DirectoryPictures), "ALH Pro");
		if (!file2.Exists())
		{
			file2.Mkdirs();
		}
		Java.IO.File file3 = new Java.IO.File(file2, UniqueName(file2, displayName));
		await CopyFileAsync(srcPath, file3.AbsolutePath, ct).ConfigureAwait(false);
		return new SaveResult(file3.AbsolutePath, InGallery: false);
	}

	private static async Task<bool> TryRequestStoragePermission()
	{
		try
		{
			PermissionStatus permissionStatus = await Permissions.RequestAsync<Permissions.StorageWrite>();
			if (permissionStatus != PermissionStatus.Granted)
			{
				AppDebug.Log($"存储权限结果:{permissionStatus}(用户拒绝或系统不支持)");
			}
			return permissionStatus == PermissionStatus.Granted;
		}
		catch (Exception ex)
		{
			AppDebug.Log("⚠ 申请存储权限本身失败: " + ex.GetType().Name + ": " + ex.Message.Split('\n')[0]);
			return false;
		}
	}

	private static string UniqueName(Java.IO.File dir, string displayName)
	{
		if (!new Java.IO.File(dir, displayName).Exists())
		{
			return displayName;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(displayName);
		string extension = Path.GetExtension(displayName);
		for (int i = 1; i < 1000; i++)
		{
			string text = $"{fileNameWithoutExtension}_{i}{extension}";
			if (!new Java.IO.File(dir, text).Exists())
			{
				return text;
			}
		}
		return $"{fileNameWithoutExtension}_{DateTime.Now.Ticks}{extension}";
	}
#else
	private static async Task<SaveResult> SaveIosAsync(string srcPath, string displayName, bool video, CancellationToken ct)
	{
		ct.ThrowIfCancellationRequested();
		try
		{
			PHAuthorizationStatus status = PHPhotoLibrary.GetAuthorizationStatus(PHAccessLevel.AddOnly);
			if (status == PHAuthorizationStatus.NotDetermined)
			{
				var tcs = new TaskCompletionSource<PHAuthorizationStatus>();
				PHPhotoLibrary.RequestAuthorization(PHAccessLevel.AddOnly, s => tcs.TrySetResult(s));
				status = await tcs.Task.ConfigureAwait(false);
			}
			if (status == PHAuthorizationStatus.Authorized || status == PHAuthorizationStatus.Limited)
			{
				var done = new TaskCompletionSource<bool>();
				PHPhotoLibrary.SharedPhotoLibrary.PerformChanges(() =>
				{
					var request = PHAssetCreationRequest.CreationRequestForAsset();
					using var url = NSUrl.FromFilename(srcPath);
					request.AddResource(video ? PHAssetResourceType.Video : PHAssetResourceType.Photo, url, (PHAssetResourceCreationOptions)null);
				}, (success, error) => done.TrySetResult(error == null && success));
				bool ok = await done.Task.ConfigureAwait(false);
				if (ok) return new SaveResult(srcPath, InGallery: true);
				AppDebug.Log("⚠ 相册写入失败,退回应用目录");
			}
			else
			{
				AppDebug.Log("⚠ 未授予相册权限,改为保存至应用目录");
			}
		}
		catch (Exception ex)
		{
			AppDebug.Log("⚠ 保存到相册失败,退回应用目录: " + ex.GetType().Name + ": " + ex.Message.Split('\n')[0]);
		}
		string dir = Path.Combine(FileSystem.AppDataDirectory, "ALH Pro");
		Directory.CreateDirectory(dir);
		string dst = UniqueName(dir, displayName);
		await CopyFileAsync(srcPath, dst, ct).ConfigureAwait(false);
		return new SaveResult(dst, InGallery: false);
	}

	private static string UniqueName(string dir, string displayName)
	{
		if (!System.IO.File.Exists(System.IO.Path.Combine(dir, displayName))) return displayName;
		string stem = System.IO.Path.GetFileNameWithoutExtension(displayName);
		string ext = System.IO.Path.GetExtension(displayName);
		for (int i = 1; i < 1000; i++)
		{
			string name = $"{stem}_{i}{ext}";
			if (!System.IO.File.Exists(System.IO.Path.Combine(dir, name))) return name;
		}
		return $"{stem}_{DateTime.Now.Ticks}{ext}";
	}

	private static string MimeOf(string displayName)
	{
		switch (Path.GetExtension(displayName).ToLowerInvariant())
		{
		case ".jpg":
		case ".jpeg":
			return "image/jpeg";
		case ".mp4":
			return "video/mp4";
		default:
			return "image/png";
		}
	}
#endif
}
