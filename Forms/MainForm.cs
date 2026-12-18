using CollegeDormitory.Data;
using CollegeDormitory.Models;
using Microsoft.EntityFrameworkCore;

namespace CollegeDormitory.Forms;

public class MainForm : Form
{
    readonly TabControl tabs = new() { Dock = DockStyle.Fill };
    public MainForm()
    {
        Text = "Polytechnic College Dormitory — Жатақхананы басқару";
        Width = 1180; Height = 720; StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        var header = new Label { Text = "КОЛЛЕДЖ СТУДЕНТТЕРІН ЖАТАҚХАНАҒА ОРНАЛАСТЫРУ ЖҮЙЕСІ",
            Dock = DockStyle.Top, Height = 58, TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Color.FromArgb(37, 67, 112) };
        Controls.Add(tabs); Controls.Add(header);
        tabs.TabPages.Add(BuildStudents());
        tabs.TabPages.Add(BuildRooms());
        tabs.TabPages.Add(BuildApplications());
        tabs.TabPages.Add(BuildAccommodation());
    }

    TabPage BuildStudents()
    {
        var page = new TabPage("Студенттер");
        var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 125, Padding = new Padding(8), AutoScroll = true };
        var name = Field(panel, "Аты-жөні", 180); var group = Field(panel, "Тобы", 100);
        var spec = Field(panel, "Мамандығы", 170); var course = Field(panel, "Курсы", 55);
        var phone = Field(panel, "Телефон", 130);
        var grid = Grid(); grid.Dock = DockStyle.Fill;
        var btn = Button("Студент қосу");
        btn.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(group.Text) ||
                string.IsNullOrWhiteSpace(spec.Text) || !int.TryParse(course.Text, out int c) || c < 1 || c > 6)
            { MessageBox.Show("Міндетті өрістерді дұрыс толтырыңыз. Курс 1–6 аралығында болуы керек."); return; }
            using var db = new AppDbContext();
            db.Students.Add(new Student { FullName=name.Text.Trim(), GroupName=group.Text.Trim(),
                Specialty=spec.Text.Trim(), Course=c, Phone=phone.Text.Trim() });
            db.SaveChanges(); LoadStudents(grid);
            name.Clear(); group.Clear(); spec.Clear(); course.Clear(); phone.Clear();
        };
        panel.Controls.Add(btn); page.Controls.Add(grid); page.Controls.Add(panel); LoadStudents(grid);
        return page;
    }

    TabPage BuildRooms()
    {
        var page = new TabPage("Бөлмелер");
        var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 75, Padding = new Padding(8) };
        var number = Field(panel, "Бөлме №", 90); var floor = Field(panel, "Қабат", 70); var cap = Field(panel, "Сыйымдылығы", 100);
        var grid = Grid();
        var btn = Button("Бөлме қосу");
        btn.Click += (_, _) =>
        {
            if (!int.TryParse(number.Text,out int n) || !int.TryParse(floor.Text,out int f) ||
                !int.TryParse(cap.Text,out int c) || c < 1) { MessageBox.Show("Сандарды дұрыс енгізіңіз."); return; }
            using var db = new AppDbContext();
            if (db.Rooms.Any(x => x.RoomNumber == n)) { MessageBox.Show("Бұл бөлме бұрын енгізілген."); return; }
            db.Rooms.Add(new Room { RoomNumber=n, Floor=f, Capacity=c }); db.SaveChanges(); LoadRooms(grid);
        };
        page.Controls.Add(grid); page.Controls.Add(panel); panel.Controls.Add(btn); LoadRooms(grid);
        return page;
    }

    TabPage BuildApplications()
    {
        var page = new TabPage("Өтініштер");
        var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 190, Padding = new Padding(8), AutoScroll = true };
        var student = new ComboBox { Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
        var doc = Field(panel, "Жеке куәлік №", 140);
        var course = Field(panel, "Курс", 55);
        var address = Field(panel, "Тіркелген мекенжайы", 230);
        var studentPhone = Field(panel, "Студент телефоны", 130);
        var parentPhone = Field(panel, "Ата-анасының телефоны", 150);
        var status = new ComboBox { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
        status.Items.AddRange(["Қаралуда", "Қабылданды", "Қабылданбады"]); status.SelectedIndex = 0;
        panel.Controls.Add(new Label { Text = "Студент", AutoSize = true, Padding = new Padding(4,8,0,0) });
        panel.Controls.Add(student); panel.Controls.Add(new Label { Text = "Мәртебе", AutoSize = true, Padding = new Padding(4,8,0,0) }); panel.Controls.Add(status);
        var grid = Grid();
        void RefreshStudents()
        {
            using var db = new AppDbContext();
            student.DataSource = db.Students.OrderBy(x=>x.FullName).ToList();
            student.DisplayMember = "FullName"; student.ValueMember = "StudentID";
        }
        var btn = Button("Өтініш қосу");
        btn.Click += (_, _) =>
        {
            if (student.SelectedValue == null || !int.TryParse(course.Text,out int c) || c < 1 || c > 6 ||
                string.IsNullOrWhiteSpace(doc.Text) || string.IsNullOrWhiteSpace(address.Text) ||
                string.IsNullOrWhiteSpace(studentPhone.Text) || string.IsNullOrWhiteSpace(parentPhone.Text))
            { MessageBox.Show("Өтініштің барлық өрісін толтырыңыз. Курс 1–6 болуы керек."); return; }
            using var db = new AppDbContext();
            db.Applications.Add(new Application { StudentID=(int)student.SelectedValue, ApplicationDate=DateTime.Today,
                Status=status.Text, IINDocument=doc.Text.Trim(), Course=c, RegistrationAddress=address.Text.Trim(),
                StudentPhone=studentPhone.Text.Trim(), ParentPhone=parentPhone.Text.Trim() });
            db.SaveChanges(); LoadApplications(grid);
            MessageBox.Show("Өтініш сақталды.");
        };
        panel.Controls.Add(btn); page.Controls.Add(grid); page.Controls.Add(panel);
        RefreshStudents(); LoadApplications(grid);
        return page;
    }

    TabPage BuildAccommodation()
    {
        var page = new TabPage("Орналастыру");
        var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 75, Padding = new Padding(8) };
        var students = new ComboBox { Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
        var rooms = new ComboBox { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
        var grid = Grid();
        using (var db = new AppDbContext())
        {
            students.DataSource=db.Students.OrderBy(x=>x.FullName).ToList(); students.DisplayMember="FullName"; students.ValueMember="StudentID";
            rooms.DataSource=db.Rooms.OrderBy(x=>x.RoomNumber).ToList(); rooms.DisplayMember="RoomNumber"; rooms.ValueMember="RoomID";
        }
        panel.Controls.Add(new Label { Text="Студент", AutoSize=true, Padding=new Padding(4,8,0,0) }); panel.Controls.Add(students);
        panel.Controls.Add(new Label { Text="Бөлме", AutoSize=true, Padding=new Padding(4,8,0,0) }); panel.Controls.Add(rooms);
        var btn=Button("Орналастыру");
        btn.Click += (_,_) =>
        {
            if (students.SelectedValue==null || rooms.SelectedValue==null) { MessageBox.Show("Алдымен студент пен бөлмені қосыңыз."); return; }
            using var db=new AppDbContext();
            int sid=(int)students.SelectedValue, rid=(int)rooms.SelectedValue;
            var room=db.Rooms.Find(rid)!;
            int occupied=db.Accommodations.Count(x=>x.RoomID==rid && x.Status=="Орналастырылды" && x.CheckOutDate==null);
            if (occupied>=room.Capacity) { MessageBox.Show("Бөлмеде бос орын жоқ."); return; }
            if (db.Accommodations.Any(x=>x.StudentID==sid && x.Status=="Орналастырылды" && x.CheckOutDate==null))
            { MessageBox.Show("Бұл студент жатақханаға орналастырылған."); return; }
            db.Accommodations.Add(new Accommodation { StudentID=sid, RoomID=rid, CheckInDate=DateTime.Today });
            db.SaveChanges(); LoadAccommodation(grid); MessageBox.Show("Студент орналастырылды.");
        };
        panel.Controls.Add(btn); page.Controls.Add(grid); page.Controls.Add(panel); LoadAccommodation(grid);
        return page;
    }

    static TextBox Field(FlowLayoutPanel p, string label, int width)
    {
        var box=new TextBox { Width=width, PlaceholderText=label, Margin=new Padding(4,8,4,4) };
        p.Controls.Add(box); return box;
    }
    static Button Button(string text) => new() { Text=text, AutoSize=true, Height=34, BackColor=Color.FromArgb(43,93,160), ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Margin=new Padding(8) };
    static DataGridView Grid() => new() { ReadOnly=true, AllowUserToAddRows=false, AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode=DataGridViewSelectionMode.FullRowSelect, BackgroundColor=Color.White, Dock=DockStyle.Fill };
    static void LoadStudents(DataGridView g) { using var db=new AppDbContext(); g.DataSource=db.Students.AsNoTracking().ToList(); }
    static void LoadRooms(DataGridView g)
    {
        using var db=new AppDbContext();
        var data=db.Rooms.AsNoTracking().ToList().Select(r=>new { r.RoomID, r.RoomNumber, r.Floor, r.Capacity,
            Орналасқан=db.Accommodations.Count(a=>a.RoomID==r.RoomID && a.Status=="Орналастырылды" && a.CheckOutDate==null),
            БосОрын=r.Capacity-db.Accommodations.Count(a=>a.RoomID==r.RoomID && a.Status=="Орналастырылды" && a.CheckOutDate==null) }).ToList();
        g.DataSource=data;
    }
    static void LoadApplications(DataGridView g) { using var db=new AppDbContext(); g.DataSource=db.Applications.Include(a=>a.Student).AsNoTracking()
        .Select(a=>new { a.ApplicationID, Студент=a.Student!.FullName, a.ApplicationDate, a.Status, ЖекеКуәлік=a.IINDocument,
        a.Course, ТіркелгенМекенжай=a.RegistrationAddress, СтудентТелефоны=a.StudentPhone, АтаАнаТелефоны=a.ParentPhone }).ToList(); }
    static void LoadAccommodation(DataGridView g) { using var db=new AppDbContext(); g.DataSource=db.Accommodations.Include(a=>a.Student).Include(a=>a.Room)
        .AsNoTracking().Select(a=>new { a.AccommodationID, Студент=a.Student!.FullName, Бөлме=a.Room!.RoomNumber,
        a.CheckInDate, a.CheckOutDate, a.Status }).ToList(); }
}
