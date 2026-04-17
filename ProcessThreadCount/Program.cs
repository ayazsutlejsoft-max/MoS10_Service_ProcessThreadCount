// See https://aka.ms/new-console-template for more information
using System.Diagnostics;
using System.IO.Compression;

Console.WriteLine("Enter the process ID: ");
int processID = Convert.ToInt32(Console.ReadLine());

int maxTime = 30;

//for(int i = 0; i < maxTime; i++)
//{
//    int prcsThrdCnt = Process.GetProcessById(processID).Threads.Count;

//    Console.WriteLine(prcsThrdCnt);

//    Thread.Sleep(60000);
//}

while (true)
{
    int prcsThrdCnt = Process.GetProcessById(processID)..Threads.Count;
    int workerThreads, completionPortThreads;
    ThreadPool.GetMaxThreads(out workerThreads, out completionPortThreads);

    //Console.WriteLine($"Maximum worker threads: {workerThreads}");
    //Console.WriteLine($"Maximum completion port threads: {completionPortThreads}");

    //Console.WriteLine(prcsThrdCnt);

    string text  = DateTime.Now.ToString() + " || Current Thread Count :" + prcsThrdCnt + " || Maximum worker threads : " + workerThreads + " || Maximum completion port threads : "+ completionPortThreads;

    WriteToFileAsync(text, "D:\\MoS 10\\Release Builds\\New folder\\ThreadCount.txt");

    Thread.Sleep(60000);
}


async Task<string> WriteToFileAsync(string fileContent, string path)
{
    string[] pi;
    string path_;
    string filename;
    DateTime datetime_file;
    string[] Zip_file_entry;
    int Zip_file_Count;
    string Zip_filename;

    string message = "";
    int FileDeadSize;
    try
    {
        FileDeadSize = 500;
        pi = path.Split('.')[0].Split('\\');
        path_ = path.Split('.')[0];
        filename = pi[pi.Length - 1];

        if (!Directory.Exists(path[0..(path.LastIndexOf("\\"))]))
        {
            Directory.CreateDirectory(path[0..(path.LastIndexOf("\\"))]);
        }
        if (!File.Exists(path))
        {
            FileStream fs1 = File.Create(path);
            fs1.Close();
        }
        else
        {
            FileInfo fileInfo_txt = new FileInfo(path);



            if (fileInfo_txt.CreationTime.Date != DateTime.Now.Date)
            {
                datetime_file = fileInfo_txt.CreationTime.Date;
            }
            else
            {
                datetime_file = DateTime.Now;
            }
            //if (fileInfo_txt.Length > 500 * Math.Pow(1024, 2) || fileInfo_txt.CreationTime.Date != DateTime.Now.Date)
            if (fileInfo_txt.Length > FileDeadSize * Math.Pow(1024, 2) || fileInfo_txt.CreationTime.Date != DateTime.Now.Date)
            {
                string fileInfo_zip_path = path_ + $"{datetime_file.Month}-{datetime_file.Day}-{datetime_file.Year}.zip";
                if (!File.Exists(fileInfo_zip_path))
                {
                    using (FileStream zipFile = File.Open(fileInfo_zip_path, FileMode.CreateNew))
                    {
                        using (var archive = new ZipArchive(zipFile, ZipArchiveMode.Update))
                        {
                            Zip_filename = filename + $"{datetime_file.Month}-{datetime_file.Day}-{datetime_file.Year}_1.txt";
                            archive.CreateEntryFromFile(path, Path.GetFileName(Zip_filename));
                        }
                    }
                }
                else
                {
                    using (FileStream zipFile = File.Open(fileInfo_zip_path, FileMode.Open))
                    {
                        using (var archive = new ZipArchive(zipFile, ZipArchiveMode.Update))
                        {

                            Zip_file_Count = 0;
                            if (archive.Entries.Count > 0)
                            {
                                Zip_file_entry = archive.Entries.Last().Name.Split('.')[0].Split('_');
                                Zip_file_Count = Convert.ToInt32(Zip_file_entry[Zip_file_entry.Length - 1]);
                            }

                            Zip_filename = filename + $"{datetime_file.Month}-{datetime_file.Day}-{datetime_file.Year}_{Zip_file_Count + 1}.txt";

                            archive.CreateEntryFromFile(path, Path.GetFileName(Zip_filename));
                        }
                    }
                }


                File.Delete(path);
                FileStream fs1 = File.Create(path);
                fs1.Close();
                File.SetCreationTime(path, DateTime.Now);

            }
        }
        StreamWriter fs = new StreamWriter(path, true);
        await using (fs.ConfigureAwait(false))
        {
            fs.WriteLine("------------------------------------------------");
            fs.WriteLine(fileContent);
        }

    }
    catch (Exception ex)
    {
        //message = ex.InnerException.ToString();
        return ex.ToString();
    }
    return message;
}
