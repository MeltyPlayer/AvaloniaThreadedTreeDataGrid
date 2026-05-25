using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using DynamicData;
using ReactiveUI;

namespace AvaloniaThreadedTreeDataGrid {
  public interface IViewModelBase
    : IReactiveNotifyPropertyChanged<IReactiveObject>,
      IHandleObservableErrors,
      IReactiveObject;

  public abstract class BViewModel : ReactiveObject, IViewModelBase;

  public record TreeNode(string Name, TreeNode[] Children);

  public class MainWindowModel : BViewModel {
    public MainWindowModel() {
      // Create the source with empty data.
      this.Source = new HierarchicalTreeDataGridSource<TreeNode>([])
        .WithHierarchicalExpanderColumn(
          "Name",
          new TreeDataGridTemplateColumn
          {
            Width = GridLength.Star,
            CellTemplate = new FuncDataTemplate<TreeNode>((x, _) => {
              // (my case is more complicated obviously)
              return new TextBlock { Text = x?.Name };
            })
          },
          x => x.Children,
          options: o => { o.Width = GridLength.Star; }); ;

      // Create the data asynchronously.
      _ = PopulateSourceAsync();
    }

    private async Task PopulateSourceAsync()
    {
      Source.Items = await Task.Run(() => CreateFakeData());
    }

    public HierarchicalTreeDataGridSource<TreeNode> Source { get; private set; }

    private static TreeNode[] CreateFakeData() {
      return new TreeNode[] {
        new TreeNode("Fruits",
        [
          new TreeNode("apples", []),
          new TreeNode("oranges", []),
        ]),
        new TreeNode("Animals",
        [
          new TreeNode("cats", []),
          new TreeNode("dogs", []),
        ]),
      };
    }
  }

  public partial class MainWindow : Window {
    public MainWindow() {
      InitializeComponent();

      this.DataContext = new MainWindowModel();
    }
  }
}