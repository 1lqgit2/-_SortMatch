namespace SortMatchPuzzle
{
    public class ToasterData
    {
        public ToasterState type;
        public string errorMessage;

        public ToasterData(ToasterState type, string message = null)
        {
            this.type = type;
            this.errorMessage = message;
        }
    }
}