# Qomicex.Avalonia
Qomicex Minecraft Launcher仓库

## Qomicex.Launcher 文档(临时放这里)
### DialogSerive
Dialog 扩展新对话框有多简单？
假设你要加一个“选择文件夹”的对话框

axaml 放 **Views/Dialogs**

ViewModel 放 **ViewModels/Dialogs**

1.创建 **SelectFolderDialogViewModel : DialogViewModelBase<string?>**

2.创建 **SelectFolderDialog.axaml**（放 TextBox + 浏览按钮）

3.实现逻辑，在 Confirm 时 **SetResult(selectedPath)**

4.调用时：

``` csharp
var folder = await _dialogService.ShowDialogAsync<SelectFolderDialogViewModel, string?>(
    () => new SelectFolderDialogViewModel());

```
一行代码搞定新对话框。