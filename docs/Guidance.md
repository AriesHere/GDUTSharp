# 不完全指南

## 使用
建议通过源码引用  
如果仅使用 GDUTSharp，则请同时将 GDUTSharp.Shared，GDUTSharp 和 GDUTSharp.SourceGen 三个项目添加到项目引用中  
如果需要额外功能，除上述引用外，还需添加对 GDUTSharp.Extra 的引用  

## 提示

可以考虑看看 GDUTSharp 下的：
- Extensions.cs

和 GDUTSharp.Shared 下的：
- Helper.cs

和 GDUTSharp.Extra 下的：
- Extensions.cs
- Helper.cs

它们针对多种场景提供的许多便捷方法
