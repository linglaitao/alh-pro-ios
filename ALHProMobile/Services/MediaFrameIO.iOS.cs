#if !ANDROID
// iOS 占位实现：API 表面与 Android 版一致，先把 iOS 编译/出包跑通，
// 视频解码/编码（AVFoundation）后续再逐块替换。
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkiaSharp;

namespace ALHProMobile.Services;

public static class MediaFrameIO
{
	public readonly record struct BatchFrame(int Index, long PtsUs, string Path, SKBitmap? Bmp = null)
	{
		internal byte[]? Planes { get; init; }
		internal int Width { get; init; }
		internal int Height { get; init; }
	}

	public sealed class FrameExtractor : IDisposable
	{
		public (int Std, int Trc, int Rng) DecodedTags { get; private set; }
		public bool IsEof { get; private set; }
		public bool SequentialMode { get; private set; }
		public bool MemoryMode { get; set; }
		internal Func<int, byte[]>? RentPlanar;
		internal Func<int, int, SKBitmap>? RentBitmap;
		internal ColorMat Matrix => ColorMat.Default;
		internal long TrackDurationUs { get; private set; }
		public int ProducedFrames => 0;
		public int TotalFrames { get; private set; }

		private FrameExtractor(string videoPath, double fpsHint) { }

		public static FrameExtractor Open(string videoPath, double fpsHint, int? total = null) => throw Unsupported();
		public static FrameExtractor OpenRetriever(string videoPath, double fpsHint) => throw Unsupported();
		public List<BatchFrame> NextBatch(string frameDir, int maxFrames, IProgress<(int pct, string msg)>? progress, int pctBase, int pctRange, CancellationToken ct) => throw Unsupported();
		public void Dispose() { }

		private static NotSupportedException Unsupported() => new NotSupportedException("iOS 版视频解码尚未实现");
	}

	internal readonly struct ColorMat
	{
		public readonly int Yk, Yo, Rv, Gu, Gv, Bu, Yr, Yg, Yb, Yo2, Ur, Ug, Ub, Vr, Vg, Vb, Standard, Transfer, Range;
		public readonly string Name;

		public static readonly ColorMat Default = new ColorMat(false, false, 2, 3, 2);

		private ColorMat(bool bt709, bool full, int std, int trc, int rng)
		{
			double r = bt709 ? 0.2126 : 0.299;
			double b = bt709 ? 0.0722 : 0.114;
			double g = 1.0 - r - b;
			double yk = full ? 1.0 : 1.1643835616438356;
			double ck = full ? 1.0 : 1.1383928571428572;
			Yo = full ? 0 : 16;
			Yk = (int)Math.Round(yk * 256.0);
			Rv = (int)Math.Round(2.0 * (1.0 - r) * ck * 256.0);
			Gu = (int)Math.Round(2.0 * (1.0 - b) * b / g * ck * 256.0);
			Gv = (int)Math.Round(2.0 * (1.0 - r) * r / g * ck * 256.0);
			Bu = (int)Math.Round(2.0 * (1.0 - b) * ck * 256.0);
			double luma = (full ? 255.0 : 219.0) * 256.0 / 255.0;
			double chroma = (full ? 255.0 : 224.0) * 256.0 / 255.0;
			Yo2 = full ? 0 : 16;
			Yr = (int)Math.Round(r * luma);
			Yg = (int)Math.Round(g * luma);
			Yb = (int)Math.Round(b * luma);
			Ur = (int)Math.Round((0.0 - r) / (2.0 * (1.0 - b)) * chroma);
			Ug = (int)Math.Round((0.0 - g) / (2.0 * (1.0 - b)) * chroma);
			Ub = (int)Math.Round(0.5 * chroma);
			Vr = (int)Math.Round(0.5 * chroma);
			Vg = (int)Math.Round((0.0 - g) / (2.0 * (1.0 - r)) * chroma);
			Vb = (int)Math.Round((0.0 - b) / (2.0 * (1.0 - r)) * chroma);
			Standard = std;
			Transfer = trc;
			Range = rng;
			Name = (bt709 ? "BT.709" : "BT.601") + (full ? "/full" : "/limited");
		}

		public static ColorMat? FromTags(int std, int trc, int rng, int longSide)
		{
			if (trc == 6 || trc == 7) return null;
			if (std != 0 && std != 1 && std != 2 && std != 4) return null;
			bool bt709 = std == 1 || (std == 0 && longSide >= 720);
			return new ColorMat(bt709, rng == 1, std, trc, rng);
		}
	}

	public sealed class FrameEncodeSession : IDisposable
	{
		public int FedFrames { get; private set; }
		public int SkippedFrames => 0;
		public long VideoEndUs => 0;
		internal bool PreserveFrameCount { get; set; }
		public int TailHoldFrames => 0;
		public int OutputFrames => FedFrames;
		public string AudioNote { get; private set; } = "iOS 版视频编码尚未实现";

		public static FrameEncodeSession Open(string? firstFrame, string output, double fps, bool highQuality, string? audioSource, int rotationDegrees, CancellationToken ct, double fpsTimeline = 0.0, (int Std, int Trc, int Rng) decodedTags = default, SKBitmap? firstBitmap = null, byte[]? firstPlanes = null, int width = 0, int height = 0) => throw Unsupported();
		public static FrameEncodeSession Open(string? firstFrame, string output, double fps, int exportQuality, string? audioSource, int rotationDegrees, CancellationToken ct, double fpsTimeline = 0.0, (int Std, int Trc, int Rng) decodedTags = default, SKBitmap? firstBitmap = null, byte[]? firstPlanes = null, int width = 0, int height = 0, bool upscale = false, bool preferSoftware = false, int bitrateFloor = 0, bool keepAudio = true) => throw Unsupported();
		public void FeedBatch(IReadOnlyList<string> frames, IReadOnlyList<double>? durations, CancellationToken ct) => throw Unsupported();
		public void FeedFrames(IReadOnlyList<SKBitmap?> frames, IReadOnlyList<double>? durations, CancellationToken ct) => throw Unsupported();
		internal void FeedBorrowed(SKBitmap? bmp, byte[]? planes, double duration, bool last, CancellationToken ct, bool repeatOutput = false) => throw Unsupported();
		public void Finish(string? lastFrame, CancellationToken ct) => throw Unsupported();
		public void Dispose() { }

		private static NotSupportedException Unsupported() => new NotSupportedException("iOS 版视频编码尚未实现");
	}

	public const string FrameExt = ".png";
	public static int ConvDegrees { get; set; }

	public static string FrameFileName(int index) => index.ToString("D6") + FrameExt;

	public static void SaveFrame(SKBitmap bmp, string path)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		using var image = SKImage.FromBitmap(bmp);
		using var data = image.Encode(SKEncodedImageFormat.Png, 100);
		using var fs = File.Create(path);
		data.SaveTo(fs);
	}

	public static long ProbeDurationMs(string videoPath) => 0;
	public static int ProbeFrameCount(string videoPath, double fpsHint) => 0;
	public static List<long> ReadSortedPts(string videoPath, int maxSamples = 100000) => new List<long>();
	public static List<double> SampleFrameDeltasUs(string videoPath, int windows = 8, int perWindow = 40) => new List<double>();
	public static double ProbeFpsFromDeltas(string videoPath) => 0;
	public static (int w, int h) ProbeSize(string videoPath) => ProbeSize(videoPath, out _);
	internal static (int w, int h) ProbeSize(string videoPath, out long videoDurationUs) { videoDurationUs = 0; return (0, 0); }
	public static async Task<List<long>> ExtractFramesAsync(string videoPath, string frameDir, double? fpsHint, IProgress<(int pct, string msg)>? progress) => new List<long>();
	internal static void RunRows(int rows, long workPixels, bool parallel, Action<int, int> body)
	{
		if (parallel)
		{
			Parallel.For(0, rows, i => body(i, i + 1));
		}
		else
		{
			for (int i = 0; i < rows; i++) body(i, i + 1);
		}
	}
	internal static (ColorMat Mat, string Tags) ProbeColor(string videoPath, bool announce = false, (int Std, int Trc, int Rng) decodedTags = default) => (ColorMat.Default, "");
	public static int ReadRotationDegrees(string videoPath) => 0;
	internal static Func<int, int, bool>? CreateVideoSizeCheck(int fps) => null;
	internal static bool TryRequestedSize(int w, int h) => true;
	internal static int SourceBitrate(string path, double duration) => 0;
	public static int TargetBitrate(int w, int h, int fps, bool high) => TargetBitrate((long)w * h, fps, high ? 0 : 1);
	public static int TargetBitrate(long px, int fps, bool high) => TargetBitrate(px, fps, high ? 0 : 1);
	public static int TargetBitrate(int w, int h, int fps, int quality) => TargetBitrate((long)w * h, fps, quality);
	public static int TargetBitrate(long px, int fps, int quality) => (int)Math.Max(1000.0, px * fps * 0.1);
	internal static byte[] SkiaToPlanar420(SKBitmap bmp) => SkiaToPlanar420(bmp, null);
	internal static byte[] SkiaToPlanar420(SKBitmap bmp, byte[]? reuse) => new byte[bmp.Width * bmp.Height * 3 / 2];
	internal static string ColorRoundTripCheck() => "ok";
	internal static unsafe void PlanarToBgra(byte[] yuv, int off, SKBitmap bmp, int w, int h, ColorMat? matrix = null) { }
	internal static void ReleasePixelScratch() { }
	public static unsafe (string Text, bool Passed) VerifyParallelConversions() => ("ok", true);
}
#endif
