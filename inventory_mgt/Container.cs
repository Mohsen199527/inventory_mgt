using DevExpress.XtraDiagram.Bars;
using DevExpress.XtraEditors;
using inventory_mgt;
class Container<T> where T : class , new()
{

    private List<Page<T>> Pages = new List<Page<T>>() ;
    public void Add<Tpage>(Shared.Life LifeType) where Tpage : T , new()
    {
       Pages.Add(new Page<T>(new Tpage()) { Scope = LifeType});
    }

    public T? GetPage<TPage>() where TPage : T , new()
    {
        var _pg = Pages.SingleOrDefault(n => n._Page is TPage);
        return _pg!.GetPage<TPage>();
    }
}

class Page<T> where T : class, new()
{
    public Shared.Life Scope = Shared.Life.LongLife;
    public T _Page;

    public Page(T Page)
    {
        _Page = Page;
    }

    public T GetPage<TPage>() where TPage : T , new()
    {
        if (Scope == Shared.Life.LongLife && _Page is not null)
        {
            return _Page;
        }
        else
        {
            if (typeof(T).GetConstructor(Type.EmptyTypes) != null)
            {
                // If T has a parameterless constructor, create a new instance
                //return Activator.CreateInstance<TPage>();
               return new TPage() ;
            }
            else
            {
                // Handle the case where T does not have a parameterless constructor
                throw new InvalidOperationException("Type T must have a parameterless constructor.");
            }
        }
    }

    //public T? GetPage()
    //{
    //    if (Scope == Shared.Life.LongLife && _Page is not null)
    //    {
    //            return _Page;
    //    }
    //    else
    //    {
    //        return new T();
    //    }
    //}

}