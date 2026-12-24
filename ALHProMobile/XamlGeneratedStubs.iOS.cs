#if !ANDROID
// 仓库里没有 App.xaml（.gitignore 忽略了 __XamlGeneratedCode__），重建版的 App.cs 还引用着两个
// XamlC 生成的资源字典类。iOS 构建用空字典占位，让 App 构造能跑起来。
using Microsoft.Maui.Controls;

namespace __XamlGeneratedCode__;

public class __TypeAE4E2B8286A23EE8 : ResourceDictionary
{
}

public class __Type99F7817A903C8A76 : ResourceDictionary
{
}
#endif
