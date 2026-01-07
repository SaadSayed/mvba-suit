namespace SuitSystem.Core.Service
{
    public class Month
    {
        public Month()
        {
        }

        public Month(int number, string name)
        {
            MonthNumber = number;
            MonthName = name;
        }

        public string MonthName { get; }
        public int MonthNumber { get; }

        public override bool Equals(object obj)
        {
            if (obj is null)
            {
                return false;
            }

            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (obj.GetType() != typeof(Month))
            {
                return false;
            }

            return Equals((Month)obj);
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public bool Equals(Month other)
        {
            if (other is null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return other.MonthNumber == MonthNumber;
        }

        public override int GetHashCode()
        {
            return MonthNumber;
        }
    }
}