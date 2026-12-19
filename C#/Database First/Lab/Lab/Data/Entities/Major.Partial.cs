namespace Lab.Data.Entities
{
    public partial class Major // same name e duita class. cz main class ta database call er sathy sathy recreate hbe.
    {
        // derived attribute
        public decimal? PerCreditFee // total tuitopn fee null tai eikhaneo null symbol(?) use korte hbe.
        {
            get
            {
                return this.TotalTuitionFee / this.TotalCredit;
            }
        }
    }
}
