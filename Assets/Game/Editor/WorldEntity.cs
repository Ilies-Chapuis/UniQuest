namespace UniQuest.EditorTools
{
    public class WorldEntity
    {
        public string Kind, Id, Name, Sprite, Joins, Enemy, Key;
        public string AppearsAfter;      // boss caché tant que celui-ci n'est pas battu
        public string[] Escort;          // ennemis qui combattent avec le boss
        public int X, Y;
        public string[] Lines, After, Victory;
        public string[] Accept, Refuse;
        public string[] Items;
    }
}
