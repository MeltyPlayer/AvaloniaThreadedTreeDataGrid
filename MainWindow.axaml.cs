using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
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
      // A: This works
      this.Source = CreateFakeData();

      // B: This doesn't work
      //Task.Run(() => this.Source = CreateFakeData());
    }

    public HierarchicalTreeDataGridSource<TreeNode> Source { get; private set; }

    private static HierarchicalTreeDataGridSource<TreeNode> CreateFakeData() {
      var nodes = new TreeNode[] {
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

      return new HierarchicalTreeDataGridSource<TreeNode>(nodes)
        .WithHierarchicalExpanderColumn(
          "Name",
          new TreeDataGridTemplateColumn {
            Width = GridLength.Star,
            CellTemplate = new FuncDataTemplate<TreeNode>((x, _) => {
              // (my case is more complicated obviously)
              return new TextBlock { Text = x.Name };
            })
          },
          x => x.Children,
          options: o => { o.Width = GridLength.Star; });
    }
  }

  public partial class MainWindow : Window {
    public MainWindow() {
      InitializeComponent();

      this.DataContext = new MainWindowModel();
    }
  }
}