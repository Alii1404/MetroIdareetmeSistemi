using Microsoft.Data.SqlClient;
using System.Data;
using System.Collections.Generic;

namespace MetroIdareetmeSistemi
{
    public class MetroMap : Panel
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MetroDB;Integrated Security=True;TrustServerCertificate=True");

        System.Windows.Forms.Timer timer =
            new System.Windows.Forms.Timer();

        Panel canvas = new Panel();
        Panel toolbar = new Panel();
        Panel scrollPanel = new Panel();

        Label lblInfo = new Label();
        Label lblState = new Label();

        List<Panel> trains = new List<Panel>();

        List<int> directions = new List<int>();
        List<int> startPoints = new List<int>();
        List<int> endPoints = new List<int>();
        List<int> initialPoints = new List<int>();

        List<int> routeLineIds = new List<int>();
        List<int> routeStarts = new List<int>();
        List<int> routeEnds = new List<int>();
        List<int> routeY = new List<int>();

        List<List<DataRow>> mainRoutes =
            new List<List<DataRow>>();

        DataRow? selectedStation = null;
        int selectedStationId = 0;

        Color dark = Color.FromArgb(11, 20, 38);
        Color panelColor = Color.FromArgb(27, 41, 64);

        public MetroMap()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = dark;
            this.ForeColor = Color.White;

            DesignMap();

            timer.Interval = 50;
            timer.Tick += Timer_Tick;

            LoadMap();
            LoadTrains();
        }

        // Xeritenin esas dizayni
        private void DesignMap()
        {
            toolbar.Dock = DockStyle.Top;
            toolbar.Height = 175;
            toolbar.BackColor = panelColor;

            scrollPanel.Dock = DockStyle.Fill;
            scrollPanel.BackColor = dark;
            scrollPanel.AutoScroll = true;

            canvas.Location = new Point(0, 0);
            canvas.Size = new Size(1000, 700);
            canvas.BackColor = dark;

            scrollPanel.Controls.Add(canvas);

            this.Controls.Add(scrollPanel);
            this.Controls.Add(toolbar);

            // Qatarlarin idare edilmesi
            Button btnStart = CreateButton(
                "Başlat", 20, 15, Color.SeaGreen);

            Button btnStop = CreateButton(
                "Dayandır", 175, 15, Color.Firebrick);

            Button btnReset = CreateButton(
                "Sıfırla", 330, 15, Color.RoyalBlue);

            btnStart.Click += BtnStart_Click;
            btnStop.Click += BtnStop_Click;
            btnReset.Click += BtnReset_Click;

            lblState.Text = "Dayandırılıb";
            lblState.ForeColor = Color.Gold;
            lblState.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            lblState.Location = new Point(495, 25);
            lblState.AutoSize = true;

            toolbar.Controls.Add(lblState);

            // Stansiyanin yerini deyismek
            Button btnLeft = CreateButton(
                "← Sola çək", 20, 75, Color.DarkSlateBlue);

            Button btnRight = CreateButton(
                "Sağa çək →", 175, 75, Color.DarkSlateBlue);

            btnLeft.Click += BtnLeft_Click;
            btnRight.Click += BtnRight_Click;

            Label lblHelp = new Label();

            lblHelp.Text =
                "Yerini dəyişmək üçün stansiyanı seçin.";

            lblHelp.ForeColor = Color.Silver;
            lblHelp.Location = new Point(335, 87);
            lblHelp.AutoSize = true;

            toolbar.Controls.Add(lblHelp);

            // Secilmis stansiyanin melumatlari
            lblInfo.Text =
                "Məlumat üçün stansiyanın üzərinə basın.";

            lblInfo.Dock = DockStyle.Bottom;
            lblInfo.Height = 45;
            lblInfo.BackColor = Color.FromArgb(17, 30, 50);
            lblInfo.ForeColor = Color.White;
            lblInfo.Font = new Font("Segoe UI", 10);
            lblInfo.TextAlign = ContentAlignment.MiddleCenter;

            toolbar.Controls.Add(lblInfo);
        }

        // Duymelerin yaradılması
        private Button CreateButton(
            string text, int x, int y, Color color)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(140, 45);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;

            toolbar.Controls.Add(btn);

            return btn;
        }

        // Stansiyalarin SQL-den oxunmasi
        private void LoadMap()
        {
            try
            {
                SqlDataAdapter lineAdapter = new SqlDataAdapter(
                    "SELECT Id, Name, Color FROM Lines ORDER BY Id",
                    con);

                DataTable lines = new DataTable();

                lineAdapter.Fill(lines);

                SqlDataAdapter stationAdapter = new SqlDataAdapter(
                    "SELECT Stations.Id, Stations.Name, " +
                    "Stations.LineId, Stations.Status, " +
                    "Lines.Name AS LineName, " +
                    "ISNULL(Stations.MapOrder, Stations.Id) AS DisplayOrder " +
                    "FROM Stations " +
                    "INNER JOIN Lines ON Stations.LineId = Lines.Id " +
                    "ORDER BY DisplayOrder, Stations.Id",
                    con);

                DataTable stations = new DataTable();

                stationAdapter.Fill(stations);

                int y = 100;

                foreach (DataRow line in lines.Rows)
                {
                    int lineId =
                        Convert.ToInt32(line["Id"]);

                    string lineName =
                        line["Name"].ToString();

                    Color lineColor = Color.FromName(
                        line["Color"].ToString());

                    List<DataRow> mainStations =
                        new List<DataRow>();

                    List<DataRow> branchStations =
                        new List<DataRow>();

                    List<DataRow> shuttleStations =
                        new List<DataRow>();

                    DataRow? narimanov = null;
                    DataRow? bakmil = null;

                    // Nerimanov ve Bakmil stansiyalarini tapiriq
                    if (lineId == 1)
                    {
                        foreach (DataRow station in stations.Rows)
                        {
                            int stationId =
                                Convert.ToInt32(station["Id"]);

                            int stationLineId =
                                Convert.ToInt32(station["LineId"]);

                            if (stationLineId == lineId)
                            {
                                if (stationId == 5)
                                {
                                    narimanov = station;
                                }

                                if (stationId == 6)
                                {
                                    bakmil = station;
                                }
                            }
                        }
                    }

                    // Stansiyalari xetlere gore ayiririq
                    foreach (DataRow station in stations.Rows)
                    {
                        int stationLineId =
                            Convert.ToInt32(station["LineId"]);

                        int stationId =
                            Convert.ToInt32(station["Id"]);

                        if (stationLineId != lineId)
                        {
                            continue;
                        }

                        // Bakmil ayrica qol kimi gosterilir
                        if (lineId == 1 &&
                            stationId == 6 &&
                            narimanov != null &&
                            bakmil != null)
                        {
                            continue;
                        }

                        // Cefer Cabbarli ve Xetai
                        if (lineId == 2 &&
                            (stationId == 22 || stationId == 23))
                        {
                            shuttleStations.Add(station);
                        }
                        else
                        {
                            mainStations.Add(station);
                        }
                    }

                    // Esas metro xetti
                    CreateMetroLine(
                        lineName,
                        mainStations,
                        lineColor,
                        y,
                        lineId,
                        true);

                    y += 145;

                    // Bakmil qolu
                    if (lineId == 1 &&
                        narimanov != null &&
                        bakmil != null)
                    {
                        branchStations.Add(narimanov);
                        branchStations.Add(bakmil);

                        CreateMetroLine(
                            "Bakmil qolu",
                            branchStations,
                            lineColor,
                            y,
                            lineId,
                            false);

                        y += 145;
                    }

                    // Cefer Cabbarli - Xetai
                    if (shuttleStations.Count > 0)
                    {
                        CreateMetroLine(
                            "Yaşıl xətt – ayrıca marşrut",
                            shuttleStations,
                            lineColor,
                            y,
                            lineId,
                            false);

                        y += 145;
                    }
                }

                Label lblNote = new Label();

                lblNote.Text =
                    "Metro xəritəsi - tədris simulyasiyası";

                lblNote.ForeColor = Color.Silver;
                lblNote.Location = new Point(25, y);
                lblNote.AutoSize = true;

                canvas.Controls.Add(lblNote);

                canvas.Height = y + 60;

                if (selectedStation != null)
                {
                    ShowStationInfo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Metro xettinin yaradılması
        private void CreateMetroLine(
            string lineName,
            List<DataRow> stations,
            Color color,
            int y,
            int lineId,
            bool mainRoute)
        {
            Label lblLine = new Label();

            lblLine.Text = lineName;
            lblLine.ForeColor = color;

            lblLine.Font = new Font(
                "Segoe UI", 15, FontStyle.Bold);

            lblLine.Location = new Point(25, y - 85);
            lblLine.AutoSize = true;

            canvas.Controls.Add(lblLine);

            if (stations.Count == 0)
            {
                Label empty = new Label();

                empty.Text = "Bu xətdə stansiya yoxdur.";
                empty.ForeColor = Color.Silver;
                empty.Location = new Point(25, y - 35);
                empty.AutoSize = true;

                canvas.Controls.Add(empty);
                return;
            }

            if (mainRoute)
            {
                mainRoutes.Add(stations);
            }

            int startX = 75;
            int distance = 115;

            int endX = startX +
                (stations.Count - 1) * distance;

            Panel line = new Panel();

            line.BackColor = color;
            line.Location = new Point(startX, y);

            line.Size = new Size(
                Math.Max(5, endX - startX), 5);

            canvas.Controls.Add(line);

            // Butun stansiyalari yaradir
            for (int i = 0; i < stations.Count; i++)
            {
                int x = startX + i * distance;

                CreateStation(
                    stations[i], x, y, color);
            }

            // Xeritenin olcusunu avtomatik artirir
            if (canvas.Width < endX + 100)
            {
                canvas.Width = endX + 100;
            }

            // Qatarlarin hereket edeceyi xett
            if (mainRoute && stations.Count > 1)
            {
                routeLineIds.Add(lineId);
                routeStarts.Add(startX);
                routeEnds.Add(endX);
                routeY.Add(y);
            }
        }

        // Stansiyanin yaradılması
        private void CreateStation(
            DataRow row, int x, int y, Color color)
        {
            string name = row["Name"].ToString();
            string status = row["Status"].ToString();

            int id = Convert.ToInt32(row["Id"]);

            Button station = new Button();

            station.Size = new Size(19, 19);
            station.Location = new Point(x - 9, y - 7);
            station.FlatStyle = FlatStyle.Flat;
            station.FlatAppearance.BorderSize = 3;
            station.FlatAppearance.BorderColor = color;
            station.Cursor = Cursors.Hand;

            // Stansiyanin veziyyetine gore rengi
            if (status == "Aktiv")
            {
                station.BackColor = Color.White;
            }
            else if (status == "Təmirdə")
            {
                station.BackColor = Color.Gold;
            }
            else
            {
                station.BackColor = Color.Gray;
            }

            station.Tag = row;
            station.Click += Station_Click;

            canvas.Controls.Add(station);
            station.BringToFront();

            Label lbl = new Label();

            lbl.Text = name;
            lbl.Font = new Font("Segoe UI", 9);
            lbl.ForeColor = Color.White;

            lbl.Size = new Size(112, 40);
            lbl.Location = new Point(x - 56, y - 50);

            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Cursor = Cursors.Hand;

            lbl.Tag = row;
            lbl.Click += Station_Click;

            if (status != "Aktiv")
            {
                lbl.ForeColor = Color.Silver;
            }

            // Evvel secilmis stansiyani yadda saxlayir
            if (id == selectedStationId)
            {
                selectedStation = row;
                lbl.BackColor = Color.FromArgb(37, 99, 235);
            }

            canvas.Controls.Add(lbl);
            lbl.BringToFront();
        }

        // Stansiyaya basanda melumat gosterilir
        private void Station_Click(object sender, EventArgs e)
        {
            Control control = (Control)sender;

            selectedStation = (DataRow)control.Tag;

            selectedStationId =
                Convert.ToInt32(selectedStation["Id"]);

            // Secilmis stansiyanin rengini deyisir
            foreach (Control item in canvas.Controls)
            {
                if (item is Label && item.Tag is DataRow)
                {
                    DataRow row = (DataRow)item.Tag;

                    int id = Convert.ToInt32(row["Id"]);

                    if (id == selectedStationId)
                    {
                        item.BackColor =
                            Color.FromArgb(37, 99, 235);
                    }
                    else
                    {
                        item.BackColor = dark;
                    }
                }
            }

            ShowStationInfo();
        }

        // Secilmis stansiyanin melumatlari
        private void ShowStationInfo()
        {
            if (selectedStation != null)
            {
                lblInfo.Text =
                    "ID: " + selectedStation["Id"] +
                    "    |    Stansiya: " + selectedStation["Name"] +
                    "    |    Xətt: " + selectedStation["LineName"] +
                    "    |    Vəziyyəti: " + selectedStation["Status"];
            }
        }

        // Stansiyani sola cekmek
        private void BtnLeft_Click(object sender, EventArgs e)
        {
            MoveStation(-1);
        }

        // Stansiyani saga cekmek
        private void BtnRight_Click(object sender, EventArgs e)
        {
            MoveStation(1);
        }

        // STANSIYANIN YERINI DEYISMEK
        private void MoveStation(int direction)
        {
            if (selectedStation == null)
            {
                MessageBox.Show("Əvvəlcə xəritədən stansiya seçin!");
                return;
            }

            List<DataRow>? selectedRoute = null;

            // Stansiyanin hansi xetde oldugunu tapiriq
            foreach (List<DataRow> route in mainRoutes)
            {
                if (route.Contains(selectedStation))
                {
                    selectedRoute = route;
                    break;
                }
            }

            if (selectedRoute == null)
            {
                MessageBox.Show(
                    "Bu stansiya ayrıca marşrutdadır.");
                return;
            }

            // Stansiyanin indiki yeri
            int index = selectedRoute.IndexOf(selectedStation);

            // Stansiyanin yeni yeri
            int newIndex = index + direction;

            // Xettin serhedlerini yoxlayiriq
            if (newIndex < 0 ||
                newIndex >= selectedRoute.Count)
            {
                MessageBox.Show(
                    "Stansiyanı bu istiqamətdə daha çox çəkmək mümkün deyil!");
                return;
            }

            // Yanindaki stansiyani tapiriq
            DataRow otherStation =
                selectedRoute[newIndex];

            int firstId =
                Convert.ToInt32(selectedStation["Id"]);

            int secondId =
                Convert.ToInt32(otherStation["Id"]);

            int firstOrder =
                Convert.ToInt32(selectedStation["DisplayOrder"]);

            int secondOrder =
                Convert.ToInt32(otherStation["DisplayOrder"]);

            try
            {
                con.Open();

                // Iki stansiyanin yerini deyisirik
                string query =
                    "UPDATE Stations SET MapOrder = " +
                    "CASE WHEN Id = @firstId " +
                    "THEN @secondOrder ELSE @firstOrder END " +
                    "WHERE Id IN (@firstId, @secondId)";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@firstId", firstId);

                cmd.Parameters.AddWithValue(
                    "@secondId", secondId);

                cmd.Parameters.AddWithValue(
                    "@firstOrder", firstOrder);

                cmd.Parameters.AddWithValue(
                    "@secondOrder", secondOrder);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            finally
            {
                con.Close();
            }

            // Xeriteni avtomatik yenilemek
            RefreshMap();
        }

        // Xeritenin yenilenmesi
        private void RefreshMap()
        {
            timer.Stop();

            lblState.Text = "Dayandırılıb";
            lblState.ForeColor = Color.Gold;

            // Evvelki xeriteni temizleyirik
            while (canvas.Controls.Count > 0)
            {
                canvas.Controls[0].Dispose();
            }

            trains.Clear();
            directions.Clear();
            startPoints.Clear();
            endPoints.Clear();
            initialPoints.Clear();

            routeLineIds.Clear();
            routeStarts.Clear();
            routeEnds.Clear();
            routeY.Clear();

            mainRoutes.Clear();

            selectedStation = null;

            canvas.Size = new Size(1000, 700);

            lblInfo.Text =
                "Məlumat üçün stansiyanın üzərinə basın.";

            // Yeni stansiya ve qatar melumatlarini oxuyuruq
            LoadMap();
            LoadTrains();
        }

        // Aktiv qatarlarin SQL-den oxunmasi
        private void LoadTrains()
        {
            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT Trains.TrainNumber, " +
                    "Trains.LineId, Lines.Color " +
                    "FROM Trains " +
                    "INNER JOIN Lines ON Trains.LineId = Lines.Id " +
                    "WHERE Trains.Status = N'Aktiv' " +
                    "ORDER BY Trains.Id",
                    con);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                int[] trainCounts =
                    new int[routeLineIds.Count];

                foreach (DataRow row in dt.Rows)
                {
                    string number =
                        row["TrainNumber"].ToString();

                    int lineId =
                        Convert.ToInt32(row["LineId"]);

                    Color color = Color.FromName(
                        row["Color"].ToString());

                    int index =
                        routeLineIds.IndexOf(lineId);

                    if (index != -1)
                    {
                        CreateTrain(
                            number,
                            color,
                            routeStarts[index],
                            routeEnds[index],
                            routeY[index],
                            trainCounts[index]);

                        trainCounts[index]++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Qatarin yaradılması
        private void CreateTrain(
            string number,
            Color color,
            int start,
            int end,
            int y,
            int index)
        {
            Panel train = new Panel();

            train.Size = new Size(72, 26);
            train.BackColor = color;
            train.BorderStyle = BorderStyle.FixedSingle;

            int startX = start - 36;
            int endX = end - 36;

            int x = startX +
                (index * 160) % (endX - startX);

            train.Location = new Point(x, y + 20);

            Label lblNumber = new Label();

            lblNumber.Text = number;
            lblNumber.ForeColor = Color.White;

            lblNumber.Font = new Font(
                "Segoe UI", 9, FontStyle.Bold);

            lblNumber.Dock = DockStyle.Fill;

            lblNumber.TextAlign =
                ContentAlignment.MiddleCenter;

            train.Controls.Add(lblNumber);

            canvas.Controls.Add(train);
            train.BringToFront();

            trains.Add(train);
            directions.Add(1);
            startPoints.Add(startX);
            endPoints.Add(endX);
            initialPoints.Add(x);
        }

        // Qatarlarin hereketi
        private void Timer_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < trains.Count; i++)
            {
                Panel train = trains[i];

                train.Left += directions[i] * 2;

                if (train.Left >= endPoints[i])
                {
                    train.Left = endPoints[i];
                    directions[i] = -1;
                }

                if (train.Left <= startPoints[i])
                {
                    train.Left = startPoints[i];
                    directions[i] = 1;
                }
            }
        }

        // Hereketi baslatmaq
        private void BtnStart_Click(object sender, EventArgs e)
        {
            if (trains.Count == 0)
            {
                MessageBox.Show(
                    "Hərəkət edə biləcək aktiv qatar yoxdur!");
                return;
            }

            timer.Start();

            lblState.Text = "Hərəkət edir";
            lblState.ForeColor = Color.LightGreen;
        }

        // Hereketi dayandirmaq
        private void BtnStop_Click(object sender, EventArgs e)
        {
            timer.Stop();

            lblState.Text = "Dayandırılıb";
            lblState.ForeColor = Color.Gold;
        }

        // Qatarlarin yerini sifirlamaq
        private void BtnReset_Click(object sender, EventArgs e)
        {
            timer.Stop();

            for (int i = 0; i < trains.Count; i++)
            {
                trains[i].Left = initialPoints[i];

                directions[i] = 1;
            }

            lblState.Text = "Dayandırılıb";
            lblState.ForeColor = Color.Gold;
        }

        // Xerite baglananda resurslari temizlemek
        protected override void Dispose(bool disposing)
        {
            if (disposing && !IsDisposed)
            {
                timer.Stop();
                timer.Dispose();
                con.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}