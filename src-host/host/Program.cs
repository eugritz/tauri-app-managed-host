using System.Runtime.InteropServices;

namespace host_managed
{
    internal class Program
    {
        delegate void MyCallback();

        [DllImport("tauri_app_lib.dll")]
        static extern void run_main(MyCallback cb);

        [STAThread]
        static void Main(string[] args)
        {
            Console.WriteLine("Hello from C#!");
            run_main(() =>
            {
                Console.WriteLine("Called from Rust back into C#!");
            });
        }
    }
}
