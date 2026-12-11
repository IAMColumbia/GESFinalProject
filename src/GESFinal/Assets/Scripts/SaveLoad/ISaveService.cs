using Greed.SaveLoad;

namespace Greed.Saving
{
    public interface ISaveService
    {
        void Save(ProfileSaveData profile);
        bool TryLoad(out ProfileSaveData profile);
        void Delete();
    }
}