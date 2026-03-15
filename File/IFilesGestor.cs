namespace MyApp.File
{
    interface IFilesGestor
    {
        void ValidateExistFile(string nameFile);
        void CreateAndSAveFile(string contentFile, string nameFile);
        void DeleteFile(string nameFile);
        string ShowAllTextFile(string nameFile);
    }
}