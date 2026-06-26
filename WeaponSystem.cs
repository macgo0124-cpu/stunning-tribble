public enum WeaponId
{
    Pistol,
    Rifle,
    Shotgun
}

public static class WeaponDatabase
{
    public static float GetDamage(WeaponId id)
    {
        return id switch
        {
            WeaponId.Pistol => 20f,
            WeaponId.Rifle => 27f,
            WeaponId.Shotgun => 30f,
            _ => 10f
        };
    }

    public static float GetRange(WeaponId id)
    {
        return id switch
        {
            WeaponId.Pistol => 20f,
            WeaponId.Rifle => 27f,
            WeaponId.Shotgun => 30f,
            _ => 10f
        };
    }

    public static float GetFireRate(WeaponId id)
    {
        return id switch
        {
            WeaponId.Pistol => 20f,
            WeaponId.Rifle => 27f,
            WeaponId.Shotgun => 30f,
            _ => 10f
        };
    }
}