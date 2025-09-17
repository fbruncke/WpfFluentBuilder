using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfFluentBuilder;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void btnBuildElement_Click(object sender, RoutedEventArgs e)
    {
        //Test our HTML element
        var tag = new HtmlElement("HTML", null);
        tag.Elements.Add(new HtmlElement("h1", "Hello World"));
        tag.Elements.Add(new HtmlElement("h2", "Hello again World"));
        System.Diagnostics.Debug.WriteLine(tag); // calls tag.ToString()
    }









    private void btnBuild_Click(object sender, RoutedEventArgs e)
    {
        //Test the simple HTMLBuilder
        var builder = new HtmlBuilder("HTML");
        builder.AddChild("h1", "Hello builder World");
        builder.AddChild("h2", "Hello again builder World");
        System.Diagnostics.Debug.WriteLine(builder.ToString()); //Whos tostring am I calling?

    }







    private void btnBuildFluent_Click(object sender, RoutedEventArgs e)
    {
        //Test the fluent HTMLBuilder
        var builder = new HtmlBuilder("HTML");
        builder.AddFluentChild("h1", "Hello fluent World")
            .AddFluentChild("h2", "Hello again fluent world");
        System.Diagnostics.Debug.WriteLine(builder.ToString()); //Whos tostring am I calling?
    }







    private void btnBuildFluentFac_Click(object sender, RoutedEventArgs e)
    {
        //Test the fluent HTMLBuilder with a fac
        var builder = HtmlElement.Create("HTML");
        builder.AddFluentChild("h1", "Hello fluent fac World")
            .AddFluentChild("h2", "Hello again fluent fac World");
        System.Diagnostics.Debug.WriteLine(builder);
    }






    private void btnBuildFinal_Click(object sender, RoutedEventArgs e)
    {
        //Test the final fluent HTMLBuilder with a factory method
        HtmlElement element = HtmlElement.Create("HTML")
            .AddFluentChild("h1","hello")
            .AddFluentChild("h2", "world");
        System.Diagnostics.Debug.WriteLine(element);
        
    }
}