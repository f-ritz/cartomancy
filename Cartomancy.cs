using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Linq;
using System.Collections.Generic;
using System.IO;

class Cartomancy : Window {
    string[] suits={"Hearts","Diamonds","Clubs","Spades"};
    string[] ranks="Ace Two Three Four Five Six Seven Eight Nine Ten Jack Queen King".Split(' ');
    string[] shortNames="A 2 3 4 5 6 7 8 9 10 J Q K".Split(' ');
    string[] definitions=Read("cards.txt").Split(new[]{"\n===\n"},StringSplitOptions.None);
    static string Read(string file){return File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,file)).Replace("\r","");}
    ScrollViewer side;
    List<int> spread=new List<int>();
    TextBox query=new TextBox{Width=218,Padding=new Thickness(8),Margin=new Thickness(5)};
    ComboBox filter=new ComboBox{Width=140,Margin=new Thickness(5),Padding=new Thickness(7)};
    WrapPanel deck=new WrapPanel(), line=new WrapPanel();
    StackPanel details=new StackPanel(), actions=new StackPanel{Orientation=Orientation.Horizontal};
    int selected=0;
    static Brush Ink(string hex){return (Brush)new BrushConverter().ConvertFromString(hex);}
    string NameOf(int i){return ranks[i%13]+" of "+suits[i/13];}
    string Code(int i){return shortNames[i%13]+suits[i/13][0];}
    TextBlock Label(string s,int size){
        return new TextBlock{Text=s,FontSize=size,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(6)};
    }
    Button Btn(string title,Action run){
        var b=new Button{Content=title,Padding=new Thickness(10,6,10,6),Margin=new Thickness(4),Background=Brushes.White,BorderBrush=Ink("#B4C3BD"),Foreground=Ink("#173D35")};
        b.Click+=delegate{run();};
        return b;
    }
    Button Face(int i,bool placed){
        var b=Btn(shortNames[i%13]+"\n"+"♥♦♣♠"[i/13],delegate{
            selected=i;
            if(!placed && !spread.Contains(i)) spread.Add(i);
            Draw();
        });
        b.Width=61;b.Height=84;b.FontSize=22;b.FontFamily=new FontFamily("Georgia");
        b.Foreground=i<26?Ink("#AC303B"):Ink("#182B2B");
        b.ToolTip=NameOf(i)+(placed?"":" · Add to spread");
        System.Windows.Automation.AutomationProperties.SetName(b,NameOf(i));
        if(selected==i){b.BorderBrush=Ink("#BC8225");b.BorderThickness=new Thickness(3);}
        if(!placed && spread.Contains(i)) b.Background=Ink("#D1E5DE");
        return b;
    }
    bool Matches(int i){
        string q=query.Text.Trim().ToLowerInvariant();
        if(filter.SelectedIndex>0 && i/13!=filter.SelectedIndex-1)return false;
        if(Enumerable.Range(0,52).Any(n=>NameOf(n).ToLowerInvariant()==q))return NameOf(i).ToLowerInvariant()==q;
        string key=q.Replace(" ","");
        for(int s=0;s<4;s++)key=key.Replace("♥♦♣♠"[s],suits[s].ToLowerInvariant()[0]);
        if(Enumerable.Range(0,52).Any(n=>Code(n).ToLowerInvariant()==key))return Code(i).ToLowerInvariant()==key;
        return (NameOf(i)+" "+shortNames[i%13]+" of "+suits[i/13]+" "+definitions[i]).ToLowerInvariant().Contains(q);
    }
    bool building;
    void Draw(){
        side.ScrollToTop();deck.Children.Clear();line.Children.Clear();details.Children.Clear();actions.Children.Clear();
        var hits=Enumerable.Range(0,52).Where(Matches).ToArray();
        if(!building && hits.Length>0 && !hits.Contains(selected))selected=hits[0];
        foreach(int i in hits)deck.Children.Add(Face(i,!building));
        if(hits.Length==0)deck.Children.Add(Label("No matches. Try a card code or another keyword.",15));
        if(building){
            foreach(int i in spread)line.Children.Add(Face(i,true));
            if(spread.Count==0)line.Children.Add(Label("Choose cards below in the order you drew them.",16));
            int p=spread.IndexOf(selected);
            actions.Children.Add(Label(spread.Count+" drawn",15));
            if(p>0)actions.Children.Add(Btn("Earlier",delegate{Move(p,p-1);}));
            if(p>=0 && p<spread.Count-1)actions.Children.Add(Btn("Later",delegate{Move(p,p+1);}));
            if(p>=0)actions.Children.Add(Btn("Remove",delegate{spread.RemoveAt(p);if(spread.Count>0)selected=spread[Math.Min(p,spread.Count-1)];Draw();}));
            if(spread.Count>0)actions.Children.Add(Btn("Clear spread",delegate{spread.Clear();Draw();}));
            if(p<0)return;
            details.Children.Add(Label("POSITION "+(p+1),13));
        } else if(hits.Length==0)return;
        details.Children.Add(Label(NameOf(selected),25));
        details.Children.Add(Label(definitions[selected],17));
    }
    void Move(int from,int to){spread.RemoveAt(from);spread.Insert(to,selected);Draw();}
    public Cartomancy(){
        Title="Cartomancy";Width=1080;Height=780;MinWidth=780;MinHeight=560;FontSize=15;
        Background=Ink("#F5F3ED");Foreground=Ink("#163D35");
        var root=new DockPanel{Margin=new Thickness(22)};
        Content=root;
        var top=new StackPanel();
        DockPanel.SetDock(top,Dock.Top);root.Children.Add(top);
        var nav=new StackPanel{Orientation=Orientation.Horizontal};
        nav.Children.Add(Label("Cartomancy   ",28));
        nav.Children.Add(Btn("Encyclopedia",delegate{building=false;Draw();}));
        nav.Children.Add(Btn("Manual spread",delegate{building=true;if(spread.Count>0)selected=spread.Last();Draw();}));
        nav.Children.Add(Btn("Reference guide",delegate{
            var guide=new Window{Title="Suits, numbers and court cards",Owner=this,Width=690,Height=620,Background=Background,Foreground=Foreground,WindowStartupLocation=WindowStartupLocation.CenterOwner};
            guide.Content=new ScrollViewer{Content=Label(Read("guide.txt"),16),Padding=new Thickness(18),VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
            guide.ShowDialog();
        }));
        top.Children.Add(nav);
        top.Children.Add(actions);
        top.Children.Add(new ScrollViewer{Content=line,MaxHeight=190,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
        var search=new StackPanel{Orientation=Orientation.Horizontal};
        search.Children.Add(Label("Search",16));search.Children.Add(query);
        filter.Items.Add("All suits");foreach(var s in suits)filter.Items.Add(s);filter.SelectedIndex=0;
        search.Children.Add(filter);search.Children.Add(Btn("Reset",delegate{query.Clear();filter.SelectedIndex=0;}));
        top.Children.Add(search);
        side=new ScrollViewer{Content=details,Width=380,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
        DockPanel.SetDock(side,Dock.Right);root.Children.Add(side);
        root.Children.Add(new ScrollViewer{Content=deck,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
        query.TextChanged+=delegate{Draw();};filter.SelectionChanged+=delegate{Draw();};Draw();
    }
    [STAThread] static void Main(string[] args){
        var app=new Cartomancy();
        if(args.Contains("--test")){try{
            if(app.definitions.Length!=52||app.definitions.Any(String.IsNullOrWhiteSpace))throw new Exception("Incomplete deck");
            if(!app.definitions[19].Contains("Nest egg") || !app.definitions[49].Contains("Modern Meanings") || !Read("guide.txt").Contains("Basic Suit"))throw new Exception("Reference");
            app.query.Text="7D";if(app.selected!=19||app.deck.Children.Count!=1)throw new Exception("Search");
            app.query.Clear();app.building=true;
            foreach(int i in new[]{19,4,36,49,38,19})app.Face(i,false).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            if(app.spread.Count!=5)throw new Exception("Manual draw");
            app.Move(0,1);if(app.spread[1]!=19)throw new Exception("Order");
            }catch{Environment.Exit(1);}
            return;
        }
        new Application().Run(app);
    }
}