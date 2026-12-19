using System.Data.Entity;

namespace ShoeStore_Toksar 
{
    public partial class ShoeStore_ToxarEntities
    {
        public static ShoeStore_ToxarEntities GetContext()
        {
            return new ShoeStore_ToxarEntities();
        }
    }
}