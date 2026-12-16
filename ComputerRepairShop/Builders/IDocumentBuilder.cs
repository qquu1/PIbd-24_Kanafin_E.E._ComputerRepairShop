namespace ComputerRepairShop.Builders
{
    public interface IDocumentBuilder
    {
        void AddTitle(string title);
        void AddText(string text);
        void Save(string filePath);

    }
}