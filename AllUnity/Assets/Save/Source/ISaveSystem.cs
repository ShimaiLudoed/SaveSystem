public interface ISaveSystem
{
  void Save(string key, SaveData data);
  SaveData Load(string key);
  bool HasSave(string key);
  void Delete(string key);
}