using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace BWinFormsReview;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }

    string fileName;

    private void Worker()
    {
        Image myImage = Image.FromFile(fileName);

        Bitmap bitmap = myImage as Bitmap;

        Rectangle bmpRect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
        BitmapData data = bitmap.LockBits(bmpRect,
            System.Drawing.Imaging.ImageLockMode.ReadOnly,
            System.Drawing.Imaging.PixelFormat.Format24bppRgb);

        //Create a new bitmap
        Bitmap targetBmp = new Bitmap(1000, 500); //Deliberately hardcoded.
        Rectangle rectTarget = new Rectangle(0, 0, targetBmp.Width, targetBmp.Height);
        BitmapData targetData = targetBmp.LockBits(rectTarget,
            ImageLockMode.WriteOnly,
            PixelFormat.Format24bppRgb);

        //Tells the form (this) to call the lamba within its own thread.
        //This is necessary because UI cannot be accessed from other threads than the one which created it.
        this.Invoke(() =>
        {
            progressBar.Style = ProgressBarStyle.Blocks;
        });
    }

    private void buttonOpenPicture_Click(object sender, EventArgs e)
    {
        if (openFileDialog.ShowDialog() is not DialogResult.OK)
        {
            return;
        }

        fileName = openFileDialog.FileName;

        progressBar.Style = ProgressBarStyle.Marquee;

        Thread t = new Thread(Worker);
        t.Start();

        //Do not use this in the UI thread.  It will block the UI.\
        //And, btw, this also causes deadlock because t calls this.Invoke,
        //and Join prevents the form from actually executing it.
        //t.Join();
    }
}
