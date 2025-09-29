namespace Features.Musics.ReadList;

public class Response
{
    public List<Item> List { get; set; } = [];
    public class Item
    {
        public string BandName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
