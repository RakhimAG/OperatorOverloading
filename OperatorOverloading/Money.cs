namespace OperatorOverloading;

public class Money
{
    private int dollars;
    private int cents;

    public Money(int dollars, int cents)
    {
        if (dollars < 0)
            throw new ArgumentException("Dollars can't be negative!");
        
        this.dollars = dollars;
        
        if (cents < 0)
            throw new ArgumentException($"Cents can't be negative!");

        this.cents = cents;
        if (cents > 99)
            ValidateCents();
    }

    public Money() : this(0, 0) { }

    private void ValidateCents()
    {
        int n = cents / 100;
        cents -= 100 * n;
        dollars += n;
    }

    #region Operators
    public static bool operator <(Money mny1, Money mny2)
    {
        if (mny1.dollars < mny2.dollars)
            return true;
        else if (mny1.cents < mny2.cents && mny1 == mny2)
            return true;

        return false;
    }

    public static bool operator <(Money money, int dollars) =>
        money.dollars < dollars;

    public static bool operator <(int dollars, Money money) =>
        money.dollars < dollars;

    public static bool operator >(Money mny1, Money mny2)
    {
        if (mny1.dollars > mny2.dollars)
            return true;
        else if (mny1.cents > mny2.cents && mny1 == mny2)
            return true;

        return false;
    }

    public static bool operator >(Money mny, int dollars)=>
        mny.dollars > dollars;

    public static bool operator >(int dollars, Money money) =>
        money.dollars > dollars;

    public static bool operator ==(Money mny1, Money mny2) =>
        mny1.Equals(mny2);

    public static bool operator !=(Money mny1, Money mny2) =>
        !mny1.Equals(mny2);

    public static Money operator +(Money mny1, Money mny2) =>
        new Money(mny1.dollars + mny2.dollars, mny1.cents + mny2.cents);

    public static Money operator -(Money mny1, Money mny2)
    {
        if (mny2 > mny1)
            throw new InvalidOperationException("Result can't be negative!");

        int new_dollars = mny1.dollars - mny2.dollars;
        int new_cents = mny1.cents - mny2.cents;
        if (new_cents < 0)
        {
            new_cents += 100;
            new_dollars--;
        }

        return new Money(new_dollars, new_cents);
    }
    
    public static Money operator ++(Money money)
    {
        money.cents++;

        if (money.cents == 100)
        {
            money.cents = 0;
            money.dollars++;
        }

        return money;
    }

    public static Money operator --(Money money)
    {
        if (money.cents == 0)
        {
            if (money.dollars == 0)
                throw new InvalidOperationException("Result can't be negative!");
            
            money.cents = 99;
            money.dollars--;
        }
        else
            money.cents--;

        return money;
    }

    #endregion

    public override string ToString() => $"{dollars}.{cents:D2}";

    public override bool Equals(object? obj)
    {
        if (obj is not Money other)
            return false;

        return  dollars == other.dollars && 
                cents == other.cents;
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(dollars, cents);
    }
}
