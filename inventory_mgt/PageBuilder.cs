using inventory_mgt.Pages;
namespace inventory_mgt
{
    public class PageBuilder<T> where T : BasedPage , new()
    {      
        public DockStyle DockStyle;
        public T? BuildPage()
        {
            return new T(){ Dock = DockStyle } as T;
        }

        public static PageBuilder<T> GetPageBuilder() 
        {
            return new PageBuilder<T>();
        }

    }

    public static class BuilderPageExtension 
    {
        public static  PageBuilder<T> Docking<T>(this PageBuilder<T> builder , DockStyle DockType) where T : BasedPage, new()
        {
            builder.DockStyle = DockType;
            return builder;
        }
    }

}
