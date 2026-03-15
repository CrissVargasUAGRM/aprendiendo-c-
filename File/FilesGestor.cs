
namespace MyApp.File
{
    using System.IO;
    class FilesGestor: IFilesGestor
    {
        public required string path {get; set;}
        public FilesGestor(string path = "C:\\FilesGestor")
        {
            this.path = path;
        }
        
        public void CreateAndSAveFile(string contentFile, string nameFile)
        {
            if (contentFile == null || contentFile == "")
            {
                Console.WriteLine("Content file cannot be null or empty.");
                throw new ArgumentException("Content file cannot be null or empty.");
            }
            
            try
            {
                string  fullPath = Path.Combine(path, nameFile);
                File.WriteAllText(fullPath, contentFile);
                Console.WriteLine($"File '{nameFile}' created and saved successfully at '{fullPath}'.'");
            } catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
                throw new IOException("Unable to create and save file.", ex); 
            }
        }

        public void DeleteFile(string nameFile)
        {
            throw new NotImplementedException();
        }

        public void ValidateExistFile(string nameFile)
        {
            try
            {
                bool fileExists = File.Exists(nameFile);
                if (fileExists)
                {
                    Console.WriteLine($"El archivo '{nameFile}' existe.");
                }
                else
                {
                    Console.WriteLine($"El archivo '{nameFile}' no existe.");
                }
            } catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
                throw new FileNotFoundException("Unable to validate file existence.", ex); 
            }
        }

        public string ShowAllTextFile(string nameFile)
        {
            try
            {
                string content = File.ReadAllText(nameFile);
                return content;
            } catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
                throw new FileNotFoundException("Unable to read file.", ex);
            }
        }
    }
}