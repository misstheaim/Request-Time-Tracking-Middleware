using Request_Time_Tracking_Middleware.Models;

namespace Request_Time_Tracking_Middleware;

public static class DataBase
{
    private static List<Profile> _profiles = new List<Profile>();

    private static int index = 0;

    public static bool AddProfile(Profile profile)
    {
        profile.Id = index++;
        _profiles.Add(profile);
        
        return true;
    }

    public static bool UpdateProfile(Profile profile, int id)
    {
        Profile? updatingProf = _profiles.Find(x => x.Id == id);

        if (updatingProf == null)
        {
            return false;
        }

        int index = _profiles.IndexOf(updatingProf);

        profile.Id = updatingProf.Id;
        
        _profiles[index] = profile;

        return true;
    }

    public static bool RemoveProfile(int id)
    {
        if (!_profiles.Exists(x => x.Id == id)) return false;

        _profiles.RemoveAt(id);

        return true;
    }

    public static Profile? GetProfile(int id)
    {
        return _profiles.FirstOrDefault(p => p.Id == id)?.Clone();
    }

    public static List<Profile> GetProfileCollection()
    {
        List<Profile> profiles = new List<Profile>();

        foreach(Profile profile in _profiles)
        {
            profiles.Add(profile.Clone());
        }

        return profiles;
    }
}
