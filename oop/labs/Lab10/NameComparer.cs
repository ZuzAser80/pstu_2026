namespace Lab10
{
    public class NameComparer : IComparer<Organisation>
    {
        public int Compare(Organisation? x, Organisation? y)
        {
            if (x is null || y is null)
                return 0;
            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
        }
    }
}
