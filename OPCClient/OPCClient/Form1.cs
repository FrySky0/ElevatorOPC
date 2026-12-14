using Microsoft.Win32;
using OPCClient.Properties;
using UnifiedAutomation.UaBase;
using UnifiedAutomation.UaClient;
using static System.Net.Mime.MediaTypeNames;

namespace OPCClient
{
    public partial class Form1 : Form
    {
        private ApplicationInstance m_Application = null;
        private Session m_Session = null;
        private Subscription m_Subscription = null;

        // Ваши переменные в коде, которые будут автоматически обновляться
        public int CurrentFloor { get; private set; }
        public int TargetFloor { get; private set; }
        public int Direction { get; private set; }
        public bool DoorOpened { get; private set; }

        public int CabinButtonFloor { get; private set; }
        public int HallButtonFloor { get; private set; }

        private const string CurrentFloorNodeId = "ns=3;s=Cabin.CurrentFloor";
        private const string TargetFloorNodeId = "ns=3;s=Cabin.TargetFloor";
        private const string DirectionNodeId = "ns=3;s=Cabin.Direction";
        private const string DoorOpenedNodeId = "ns=3;s=Door.IsOpen";

        private const string CabinButtonFloorNodeId = "ns=3;s=CabinButton.Floor";
        private const string HallButtonFloorNodeId = "ns=3;s=HallButton.Floor";

        private Button[] HallButtons;
        private Button[] CabinButtons;
        List<MonitoredItem> monitoredItems = new List<MonitoredItem>();

        public Form1(ApplicationInstance applicationInstance)
        {
            InitializeComponent();
            m_Application = applicationInstance;
            HallButtons = new Button[]
            {
                HallButton1, HallButton2, HallButton3, HallButton4, HallButton5,
                HallButton6, HallButton7, HallButton8, HallButton9, HallButton10
            };
            CabinButtons = new Button[]
            {
                CabinButton1, CabinButton2, CabinButton3, CabinButton4, CabinButton5,
                CabinButton6, CabinButton7, CabinButton8, CabinButton9, CabinButton10
            };

            for (int i = 0; i < CabinButtons.Length; i++)
            {
                // Сохраняем номер этажа (1..10)
                CabinButtons[i].Tag = i + 1; 
                HallButtons[i].Tag = i + 1;

            }

            tableElevatorPanel.Parent = ElevatorPanel;
            tableElevatorPanel.Location = new Point(
                tableElevatorPanel.Location.X - ElevatorPanel.Location.X,
                tableElevatorPanel.Location.Y - ElevatorPanel.Location.Y
                );
            tableElevatorPanel.BackColor = Color.Transparent;
            tableElevatorPanel.BringToFront();
            ElevatorPanelFloor.BackColor = Color.FromArgb(45, 45, 45);
        }
        private void Session_ServerConnectionStatusUpdate(Session sender,
                                          ServerConnectionStatusUpdateEventArgs e)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new ServerConnectionStatusUpdateEventHandler(
                                            Session_ServerConnectionStatusUpdate), sender, e);
                return;
            }
            
            if (!Object.ReferenceEquals(m_Session, sender))
            {
                return;
            }

            lock (this)
            {
                switch (e.Status)
                {
                    case ServerConnectionStatus.Disconnected:
                        ConnectDisconnectBTN.Text = "Connect";
                        break;

                    case ServerConnectionStatus.Connected:
                        ConnectDisconnectBTN.Text = "Disconnect";

                        // Автоматический запуск мониторинга при подключении
                        StartAutoMonitoring();
                        break;

                    case ServerConnectionStatus.LicenseExpired:
                        MessageBox.Show("The license has expired.");
                        ConnectDisconnectBTN.Enabled = false;
                        break;
                }
            }
        }
        private void StartAutoMonitoring()
        {
            try
            {
                // Если подписка уже была создана ранее — очищаем
                if (m_Subscription != null)
                {
                    m_Subscription.Delete();
                    m_Subscription = null;
                }

                monitoredItems.Clear();

                // Добавляем нужные переменные с метками в UserData
                monitoredItems.Add(new DataMonitoredItem(NodeId.Parse(CurrentFloorNodeId))
                {
                    UserData = nameof(CurrentFloor),
                    SamplingInterval = 250
                });

                monitoredItems.Add(new DataMonitoredItem(NodeId.Parse(TargetFloorNodeId))
                {
                    UserData = nameof(TargetFloor),
                    SamplingInterval = 250
                });
                monitoredItems.Add(new DataMonitoredItem(NodeId.Parse(DirectionNodeId))
                {
                    UserData = nameof(Direction),
                    SamplingInterval = 250
                });
                monitoredItems.Add(new DataMonitoredItem(NodeId.Parse(DoorOpenedNodeId))
                {
                    UserData = nameof(DoorOpened),
                    SamplingInterval = 250
                });
                

                // Создаем и запускаем подписку
                m_Subscription = new Subscription(m_Session)
                {
                    PublishingEnabled = true,
                    PublishingInterval = 250
                };

                m_Subscription.DataChanged += Subscription_DataChanged;
                m_Subscription.Create();

                List<StatusCode> results = m_Subscription.CreateMonitoredItems(monitoredItems);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка запуска мониторинга: " + ex.Message);
            }
        }

        private void ConnectDisconnectBTN_Click(object sender, EventArgs e)
        {
            m_Session = new Session(m_Application);

            m_Session.UseDnsNameAndPortFromDiscoveryUrl = true;
            m_Session.DefaultRequestSettings.OperationTimeout = 30000;

            // Закрепление обработчика события
            m_Session.ConnectionStatusUpdate += new
                                        ServerConnectionStatusUpdateEventHandler(
                                                 Session_ServerConnectionStatusUpdate);

            //Соединение с сервером
            m_Session.Connect(DiscoveryUrlCB.Text, SecuritySelection.None);



        }
        private void WriteValueToServer(string nodeIdString, Variant value)
        {
            if (m_Session == null || m_Session.ConnectionStatus != ServerConnectionStatus.Connected)
            {
                MessageBox.Show("Нет подключения к OPC UA серверу.");
                return;
            }

            try
            {
                List<WriteValue> nodesToWrite = new List<WriteValue>
        {
            new WriteValue
            {
                NodeId = NodeId.Parse(nodeIdString),
                AttributeId = Attributes.Value,
                Value = new DataValue
                {
                    WrappedValue = value
                }
            }
        };

                // Отправка запроса на запись на сервер
                List<StatusCode> results = m_Session.Write(nodesToWrite);

                // Проверка, принял ли сервер новое значение
                if (StatusCode.IsBad(results[0]))
                {
                    MessageBox.Show($"Сервер отклонил запись. Ошибка: {results[0]}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при записи на сервер: {ex.Message}");
            }
        }
        private void MoveElevatorImage(int floor)
        {
            ElevatorImage.Location = new System.Drawing.Point(200, 550-(floor*55));
        }
        private void UpdateFloorButtonsState()
        {
            if (CurrentFloor == TargetFloor)
            {
                try
                {
                    //ResetFloorButtonsColor();
                    HallButtons[CurrentFloor - 1].FlatAppearance.BorderColor = Color.FromKnownColor(KnownColor.ActiveBorder);
                    HallButtons[CurrentFloor - 1].FlatAppearance.BorderSize = 1;
                    CabinButtons[CurrentFloor - 1].BackgroundImage = Properties.Resources.realisticButton;
                }
                catch (Exception exception)
                {
                    DebugLabel.Text = exception.Message;
                }

            }
        }

        private void Subscription_DataChanged(Subscription subscription, DataChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new DataChangedEventHandler(Subscription_DataChanged), subscription, e);
                return;
            }

            try
            {
                if (!Object.ReferenceEquals(m_Subscription, subscription))
                {
                    return;
                }

                foreach (DataChange change in e.DataChanges)
                {
                    // 1. Обработка переменных класса 
                    if (change.MonitoredItem.UserData is string varName)
                    {
                        if (StatusCode.IsGood(change.Value.StatusCode))
                        {
                            switch (varName)
                            {
                                case nameof(CurrentFloor):
                                    CurrentFloor = change.Value.WrappedValue.ToInt32();
                                    CurrentFloorValue.Text = CurrentFloor.ToString();
                                    ElevatorPanelFloor.Text = CurrentFloor.ToString();
                                    MoveElevatorImage((int)CurrentFloor);
                                    UpdateFloorButtonsState();
                                    break;

                                case nameof(TargetFloor):
                                    TargetFloor = change.Value.WrappedValue.ToInt32();
                                    TargetFloorValue.Text = TargetFloor.ToString();
                                    UpdateFloorButtonsState();
                                    break;
                                case nameof(Direction):
                                    Direction = change.Value.WrappedValue.ToInt32();
                                    switch (Direction)
                                    {
                                        case 1:
                                            DirectionValue.Text = "Вверх";
                                            break;
                                        case 0:
                                            DirectionValue.Text = "Стоит";
                                            break;
                                        case -1:
                                            DirectionValue.Text = "Вниз";
                                            break;
                                    }
                                    break;
                                case nameof(DoorOpened):
                                    DoorOpened = change.Value.WrappedValue.ToBoolean();
                                    switch (DoorOpened)
                                    {
                                        case true:
                                            DoorOpenedValue.Text = "Открыта";
                                            ElevatorImage.Image = Properties.Resources.elevatorOpened;
                                            break;
                                        case false:
                                            DoorOpenedValue.Text = "Закрыта";
                                            ElevatorImage.Image = Properties.Resources.elevatorClosed;
                                            break;
                                    }
                                    break;
                            }
                        }
                    }
                    // 2. Обработка TextBox
                    else if (change.MonitoredItem.UserData is TextBox textBox)
                    {
                        if (StatusCode.IsGood(change.Value.StatusCode))
                        {
                            textBox.Text = change.Value.WrappedValue.ToString();
                            textBox.BackColor = Color.White;
                        }
                        else
                        {
                            textBox.Text = change.Value.StatusCode.ToString();
                            textBox.BackColor = Color.Red;
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                ExceptionDlg.Show("Error in DataChanged callback", exception);
            }
        }

        private void HallButton_Click(object sender, EventArgs e)
        {
            if (sender is Button clickedBtn && clickedBtn.Tag is int selectedFloor)
            {
                // подсвечиваем выбранную кнопку
                clickedBtn.FlatAppearance.BorderColor = Color.Red;
                clickedBtn.FlatAppearance.BorderSize = 3;
                // Отправляем новый целевой этаж на OPC UA сервер
                WriteValueToServer(HallButtonFloorNodeId, new Variant(selectedFloor));
            }
        }

        private void CabinButton_Click(object sender, EventArgs e)
        {
            if (sender is Button clickedBtn && clickedBtn.Tag is int selectedFloor)
            {

                // подсвечиваем выбранную кнопку
                clickedBtn.BackgroundImage = Properties.Resources.realisticButton_pressed;

                // Отправляем новый целевой этаж на OPC UA сервер
                WriteValueToServer(CabinButtonFloorNodeId, new Variant(selectedFloor));
            }
        }
    }
}
