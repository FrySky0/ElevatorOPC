/******************************************************************************
** Copyright (c) 2006-2023 Unified Automation GmbH All rights reserved.
**
** Software License Agreement ("SLA") Version 2.8
**
** Unless explicitly acquired and licensed from Licensor under another
** license, the contents of this file are subject to the Software License
** Agreement ("SLA") Version 2.8, or subsequent versions
** as allowed by the SLA, and You may not copy or use this file in either
** source code or executable form, except in compliance with the terms and
** conditions of the SLA.
**
** All software distributed under the SLA is provided strictly on an
** "AS IS" basis, WITHOUT WARRANTY OF ANY KIND, EITHER EXPRESS OR IMPLIED,
** AND LICENSOR HEREBY DISCLAIMS ALL SUCH WARRANTIES, INCLUDING WITHOUT
** LIMITATION, ANY WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR
** PURPOSE, QUIET ENJOYMENT, OR NON-INFRINGEMENT. See the SLA for specific
** language governing rights and limitations under the SLA.
**
** Project: .NET based OPC UA Client Server SDK
**
** Description: OPC Unified Architecture Software Development Kit.
**
** The complete license agreement can be found here:
** http://unifiedautomation.com/License/SLA/2.8/
******************************************************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.Serialization;
using UnifiedAutomation.UaBase;
using UnifiedAutomation.UaServer;
using System.Runtime.InteropServices.WindowsRuntime;

namespace YourCompany.GettingStarted
{
    /// <summary>
    /// A class that provides access to the underlying system.
    /// </summary>
    public class UnderlyingSystem : IDisposable
    {
        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="UnderlyingSystem"/> class.
        /// </summary>
        public UnderlyingSystem()
        {
            m_registers = new byte[4096];
            m_blocks = new Dictionary<int, BlockConfiguration>();
        }
        #endregion

        #region IDisposable Members
        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
        }

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources
        /// </summary>
        /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
        protected void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (m_simulationTimer != null)
                {
                    m_simulationTimer.Dispose();
                    m_simulationTimer = null;
                }
            }
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        public void Initialize()
        {
            // load the configuration file.
            Load();
            InitBlockAddresses();
            InitPropertyOffsets();
            // start the simulation timer.
            m_simulationTimer = new Timer(DoSimulation, null, 1000, 500);
        }

        /// <summary>
        /// Gets the blockAddress configurations.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<BlockConfiguration> GetBlocks()
        {
            return m_blocks.Values;
        }

        /// <summary>
        /// Reads the tag value.
        /// </summary>
        /// <param name="blockAddress">The blockAddress.</param>
        /// <param name="tag">The tag.</param>
        /// <returns>The value. null if no value exists.</returns>
        public object Read(int blockAddress, int tag)
        {
            lock (m_lock)
            {
                if (blockAddress < 0 || tag < 0)
                {
                    return null;
                }

                if (blockAddress + tag > m_position - sizeof(int))
                {
                    return null;
                }

                BlockConfiguration controller = null;

                if (!m_blocks.TryGetValue(blockAddress, out controller))
                {
                    return null;
                }

                foreach (BlockProperty property in controller.Properties)
                {
                    if (property.Offset == tag)
                    {
                        if (property.DataType == DataTypeIds.Double)
                        {
                            return (double)BitConverter.ToSingle(m_registers, blockAddress + tag);
                        }

                        if (property.DataType == DataTypeIds.Int32)
                        {
                            return BitConverter.ToInt32(m_registers, blockAddress + tag);
                        }
                        if (property.DataType == DataTypeIds.Boolean)
                        {
                            return BitConverter.ToBoolean(m_registers, blockAddress + tag);
                        }
                    }
                }

                return null;
            }
        }

        /// <summary>
        /// Writes the tag value.
        /// </summary>
        /// <param name="blockAddress">The blockAddress.</param>
        /// <param name="tag">The tag.</param>
        /// <param name="value">The value.</param>
        /// <returns>
        /// True if the write was successful.
        /// </returns>
        public bool Write(int blockAddress, int tag, object value)
        {
            lock (m_lock)
            {
                if (blockAddress < 0 || tag < 0)
                {
                    return false;
                }

                if (blockAddress + tag > m_position - sizeof(int))
                {
                    return false;
                }

                BlockConfiguration controller = null;

                if (!m_blocks.TryGetValue(blockAddress, out controller))
                {
                    return false;
                }

                foreach (BlockProperty property in controller.Properties)
                {
                    if (property.Offset == tag)
                    {
                        if (!property.Writeable)
                        {
                            return false;
                        }

                        if (property.DataType == DataTypeIds.Double)
                        {
                            Write(blockAddress, tag, (double)value);
                            return true;
                        }

                        if (property.DataType == DataTypeIds.Int32)
                        {
                            Write(blockAddress, tag, (int)value);
                            return true;
                        }
                        if (property.DataType == DataTypeIds.Boolean)
                        {
                            Write(blockAddress, tag, Convert.ToBoolean(value));
                            return true;
                        }
                    }
                }

                return false;
            }
        }

        private void Write(int blockAddress, int offset, bool value)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            Array.Copy(bytes, 0, m_registers, blockAddress + offset, bytes.Length);
        }

        /// <summary>
        /// Starts the specified object id.
        /// </summary>
        /// <param name="blockAddress">The blockAddress.</param>
        /// <returns></returns>
        public StatusCode Start(int blockAddress)
        {
            lock (m_lock)
            {
                BlockConfiguration controller = null;

                if (!m_blocks.TryGetValue(blockAddress, out controller))
                {
                    return StatusCodes.BadNodeIdUnknown;
                }

                foreach (BlockProperty property in controller.Properties)
                {
                    if (property.Name == "State")
                    {
                        Write(blockAddress, property.Offset, (int)1);
                        break;
                    }
                }

                return StatusCodes.Good;
            }
        }

        /// <summary>
        /// Stops the specified object id.
        /// </summary>
        /// <param name="blockAddress">The blockAddress.</param>
        /// <returns></returns>
        public StatusCode Stop(int blockAddress)
        {
            lock (m_lock)
            {
                BlockConfiguration controller = null;

                if (!m_blocks.TryGetValue(blockAddress, out controller))
                {
                    return StatusCodes.BadNodeIdUnknown;
                }

                foreach (BlockProperty property in controller.Properties)
                {
                    if (property.Name == "State")
                    {
                        Write(blockAddress, property.Offset, (int)0);
                        break;
                    }
                }

                return StatusCodes.Good;
            }
        }

        /// <summary>
        /// Called when to start the simulation with a set point.
        /// </summary>
        /// <param name="blockAddress">The blockAddress.</param>
        /// <param name="temperatureSetPoint">The temperature set point.</param>
        /// <param name="humditySetPoint">The humidity set point.</param>
        /// <returns></returns>
        public StatusCode StartWithSetPoint(int blockAddress, double temperatureSetPoint, double humditySetPoint)
        {
            lock (m_lock)
            {
                BlockConfiguration controller = null;

                if (!m_blocks.TryGetValue(blockAddress, out controller))
                {
                    return StatusCodes.BadNodeIdUnknown;
                }

                foreach (BlockProperty property in controller.Properties)
                {
                    if (property.Name == "TemperatureSetPoint")
                    {
                        Write(blockAddress, property.Offset, temperatureSetPoint);
                    }

                    else if (property.Name == "HumiditySetPoint")
                    {
                        Write(blockAddress, property.Offset, humditySetPoint);
                    }

                    else if (property.Name == "State")
                    {
                        Write(blockAddress, property.Offset, (int)1);
                    }
                }

                return StatusCodes.Good;
            }
        }
        #endregion

        #region Private Method
        /// <summary>
        /// Loads the configuration for the system.
        /// </summary>
        private void Load()
        {
            var assembly = PlatformUtils.GetAssembly(typeof(UnderlyingSystem));
            foreach (string resourceName in assembly.GetManifestResourceNames())
            {
                if (resourceName.EndsWith(".SystemConfiguration.xml"))
                {
                    using (Stream istrm = assembly.GetManifestResourceStream(resourceName))
                    {
                        XmlSerializer serializer = new XmlSerializer(typeof(Configuration));
                        m_configuration = (Configuration)serializer.Deserialize(istrm);
                    }
                }
            }

            if (m_configuration.Controllers != null)
            {
                for (int ii = 0; ii < m_configuration.Controllers.Length; ii++)
                {
                    ControllerConfiguration controller = m_configuration.Controllers[ii];

                    int blockAddress = m_position;
                    int offset = m_position - blockAddress;

                    BlockConfiguration data = new BlockConfiguration()
                    {
                        Address = blockAddress,
                        Name = controller.Name,
                        Type = controller.Type,
                        Properties = new List<BlockProperty>()
                    };

                    if (controller.Properties != null)
                    {
                        for (int jj = 0; jj < controller.Properties.Length; jj++)
                        {
                            ControllerProperty property = controller.Properties[jj];
                            NodeId dataTypeId = NodeId.Parse(property.DataType);
                            string value = property.Value;
                            UnifiedAutomation.UaBase.Range range = null;

                            if (!String.IsNullOrEmpty(property.Range))
                            {
                                try
                                {
                                    NumericRange nr = NumericRange.Parse(property.Range);
                                    range = new UnifiedAutomation.UaBase.Range() { High = nr.End, Low = nr.Begin };
                                }
                                catch (Exception)
                                {
                                    range = null;
                                }
                            }

                            data.Properties.Add(new BlockProperty()
                            {
                                Offset = offset,
                                Name = controller.Properties[jj].Name,
                                DataType = dataTypeId,
                                Writeable = controller.Properties[jj].Writeable,
                                Range = range
                            });

                            switch ((uint)dataTypeId.Identifier)
                            {
                                case DataTypes.Int32:
                                {
                                    Write(blockAddress, offset, (int)TypeUtils.Cast(value, BuiltInType.Int32));
                                    offset += 4;
                                    break;
                                }

                                case DataTypes.Double:
                                {
                                    Write(blockAddress, offset, (double)TypeUtils.Cast(value, BuiltInType.Double));
                                    offset += 4;
                                    break;
                                }
                                case DataTypes.Boolean:
                                {
                                    bool boolVal = (bool)TypeUtils.Cast(value, BuiltInType.Boolean);
                                    byte[] bytes = BitConverter.GetBytes(boolVal);
                                    Array.Copy(bytes, 0, m_registers, blockAddress + offset, bytes.Length);
                                    offset += bytes.Length;
                                    break;
                                }
                            }
                        }
                    }

                    m_position += offset;
                    m_blocks[blockAddress] = data;
                }
            }
        }

        /// <summary>
        /// Writes the specified offset.
        /// </summary>
        /// <param name="offset">The offset.</param>
        /// <param name="value">The value.</param>
        private void Write(int blockAddress, int offset, int value)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            Array.Copy(bytes, 0, m_registers, blockAddress + offset, bytes.Length);
        }

        /// <summary>
        /// Writes the specified offset.
        /// </summary>
        /// <param name="offset">The offset.</param>
        /// <param name="value">The value.</param>
        private void Write(int blockAddress, int offset, double value)
        {
            byte[] bytes = BitConverter.GetBytes((float)value);
            Array.Copy(bytes, 0, m_registers, blockAddress + offset, bytes.Length);
        }

        /// <summary>
        /// Does the simulation.
        /// </summary>
        /// <param name="state">The state.</param>
        private void DoSimulation(object state)
        {

            lock (m_lock)
            {
                ReadProperties();
                CalcProperties();
                WriteProperties();
            }

            //try
            //{
            //    lock (m_lock)
            //    {
            //        foreach (var blockAddress in m_blocks)
            //        {
            //            for (int ii = 0; ii < blockAddress.Value.Properties.Count - 1; ii++)
            //            {
            //                string firstName = blockAddress.Value.Properties[ii].Name;
            //                string secondName = blockAddress.Value.Properties[ii + 1].Name;

            //                if (!secondName.StartsWith(firstName) || !secondName.EndsWith("SetPoint"))
            //                {
            //                    continue;
            //                }

            //                int valueOffset = blockAddress.Value.Properties[ii].Offset;
            //                int setpointOffset = blockAddress.Value.Properties[ii + 1].Offset;

            //                double value = (double)Read(blockAddress.Key, valueOffset);
            //                double setpoint = (double)Read(blockAddress.Key, setpointOffset);

            //                Write(blockAddress.Key, valueOffset, Adjust(value, setpoint));
            //            }
            //        }
            //    }
            //}
            //catch (Exception e)
            //{
            //    TraceServer.Error(e, "Failed run simulation.");
            //}
        }

        /// <summary>
        /// Adjusts the specified value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="setPoint">The set point.</param>
        /// <returns></returns>
        private double Adjust(double value, double setPoint)
        {
            Random random = new Random();
            double delta = (Math.Abs(setPoint - value) + 1) * random.NextDouble();
            return value + ((random.Next() % 2 == 0) ? delta : -delta);
        }
        #endregion

        #region Configuration File Classes
        [XmlType(TypeName = "UnderlyingSystem.ControllerProperty", Namespace = "http://yourcompany.com/underlyingsystem")]
        public class ControllerProperty
        {
            [XmlElement(Order = 1)]
            public string Name { get; set; }

            [XmlElement(Order = 2)]
            public string DataType { get; set; }

            [XmlElement(Order = 3)]
            public string Value { get; set; }

            [XmlElement(Order = 4)]
            public bool Writeable { get; set; }

            [XmlElement(Order = 5)]
            public string Range { get; set; }
        }

        [XmlType(TypeName = "UnderlyingSystem.ControllerConfiguration", Namespace = "http://yourcompany.com/underlyingsystem")]
        public class ControllerConfiguration
        {
            [XmlElement(Order = 1)]
            public string Name { get; set; }

            [XmlElement(Order = 2)]
            public int Type { get; set; }

            [XmlElement(Order = 3)]
            public ControllerProperty[] Properties;
        }

        [XmlRoot(ElementName = "UnderlyingSystem.Configuration", Namespace = "http://yourcompany.com/underlyingsystem")]
        public class Configuration
        {
            [XmlElement(Order = 1)]
            public ControllerConfiguration[] Controllers;
        }
        #endregion

        #region Private Fields
        private object m_lock = new object();
        private byte[] m_registers;
        private int m_position;
        private Dictionary<int, BlockConfiguration> m_blocks;
        private Configuration m_configuration;
        private Timer m_simulationTimer;

        #endregion
        // Очередь вызовов этажей (FIFO: сначала 8, потом 4 и т.д.)
        private Queue<int> m_floorQueue = new Queue<int>();

        // Адреса объектов и смещения переменных


        // Список активных вызовов/назначений этажей (без дублей)
        private List<int> m_requests = new List<int>();

        // Адреса объектов и смещения переменных
        int Cabin_Addr, Door_Addr, HallBtn_Addr, CabinBtn_Addr;
        int CurrentFloor_Offset, TargetFloor_Offset, Direction_Offset;
        int IsOpen_Offset, DoorTimer_Offset;
        int HallFloor_Offset, HallLastPressed_Offset, HallQueueCount_Offset;
        int CabinFloor_Offset, CabinLastPressed_Offset, CabinQueueCount_Offset;

        // Текущие значения
        int CurrentFloor, TargetFloor, Direction;
        bool IsOpen;
        int DoorTimer;
        int HallFloor, HallLastPressed, HallQueueCount;
        int CabinFloor, CabinLastPressed, CabinQueueCount;

        int Step = 0;
        // Отдельно вызовы с этажей и нажатия внутри кабины (без дублей)
private List<int> m_hallCalls = new List<int>();
private List<int> m_cabinCalls = new List<int>();

        private void InitBlockAddresses()
        {
            foreach (var block in m_blocks)
            {
                switch (block.Value.Name)
                {
                    case "Cabin": Cabin_Addr = block.Value.Address; break;
                    case "Door": Door_Addr = block.Value.Address; break;
                    case "HallButton": HallBtn_Addr = block.Value.Address; break;
                    case "CabinButton": CabinBtn_Addr = block.Value.Address; break;
                }
            }
        }

        private void InitPropertyOffsets()
        {
            foreach (var block in m_blocks)
            {
                for (int i = 0; i < block.Value.Properties.Count; i++)
                {
                    string bName = block.Value.Name;
                    string pName = block.Value.Properties[i].Name;
                    int offset = block.Value.Properties[i].Offset;

                    if (bName == "Cabin" && pName == "CurrentFloor") CurrentFloor_Offset = offset;
                    else if (bName == "Cabin" && pName == "TargetFloor") TargetFloor_Offset = offset;
                    else if (bName == "Cabin" && pName == "Direction") Direction_Offset = offset;
                    else if (bName == "Door" && pName == "IsOpen") IsOpen_Offset = offset;
                    else if (bName == "Door" && pName == "DoorTimer") DoorTimer_Offset = offset;
                    else if (bName == "HallButton" && pName == "Floor") HallFloor_Offset = offset;
                    else if (bName == "HallButton" && pName == "LastPressed") HallLastPressed_Offset = offset;
                    else if (bName == "HallButton" && pName == "QueueCount") HallQueueCount_Offset = offset;
                    else if (bName == "CabinButton" && pName == "Floor") CabinFloor_Offset = offset;
                    else if (bName == "CabinButton" && pName == "LastPressed") CabinLastPressed_Offset = offset;
                    else if (bName == "CabinButton" && pName == "QueueCount") CabinQueueCount_Offset = offset;
                }
            }
        }

        private void ReadProperties()
        {
            CurrentFloor = (int)Read(Cabin_Addr, CurrentFloor_Offset);
            TargetFloor = (int)Read(Cabin_Addr, TargetFloor_Offset);
            Direction = (int)Read(Cabin_Addr, Direction_Offset);

            IsOpen = (bool)Read(Door_Addr, IsOpen_Offset);
            DoorTimer = (int)Read(Door_Addr, DoorTimer_Offset);

            HallFloor = (int)Read(HallBtn_Addr, HallFloor_Offset);
            HallLastPressed = (int)Read(HallBtn_Addr, HallLastPressed_Offset);
            HallQueueCount = (int)Read(HallBtn_Addr, HallQueueCount_Offset);

            CabinFloor = (int)Read(CabinBtn_Addr, CabinFloor_Offset);
            CabinLastPressed = (int)Read(CabinBtn_Addr, CabinLastPressed_Offset);
            CabinQueueCount = (int)Read(CabinBtn_Addr, CabinQueueCount_Offset);
        }

        private void WriteProperties()
        {
            Write(Cabin_Addr, CurrentFloor_Offset, CurrentFloor);
            Write(Cabin_Addr, TargetFloor_Offset, TargetFloor);
            Write(Cabin_Addr, Direction_Offset, Direction);

            Write(Door_Addr, IsOpen_Offset, IsOpen);
            Write(Door_Addr, DoorTimer_Offset, DoorTimer);

            Write(HallBtn_Addr, HallFloor_Offset, HallFloor);
            Write(HallBtn_Addr, HallLastPressed_Offset, HallLastPressed);
            Write(HallBtn_Addr, HallQueueCount_Offset, HallQueueCount);

            Write(CabinBtn_Addr, CabinFloor_Offset, CabinFloor);
            Write(CabinBtn_Addr, CabinLastPressed_Offset, CabinLastPressed);
            Write(CabinBtn_Addr, CabinQueueCount_Offset, CabinQueueCount);
        }

        private void AddCall(List<int> targetList, int floor, ref int lastPressed)
        {
            if (floor < 1 || floor > 10)
                return;

            lastPressed = floor;

            // Не добавляем, если лифт уже стоит на этом этаже
            if (Step == 0 && CurrentFloor == floor)
                return;

            // Не добавляем, если уже есть в любом из списков
            if (!m_hallCalls.Contains(floor) && !m_cabinCalls.Contains(floor))
            {
                targetList.Add(floor);
            }
        }

        private int PickNextTargetFloor()
        {
            //var allCalls = m_hallCalls.Concat(m_cabinCalls).ToList();
            //if (Direction == 1) { 
            //    if (m_hallCalls.Count != 0)
            //    {
            //        var above = m_hallCalls.Where(f => f > CurrentFloor).ToList();
            //        return above.Max();
            //    }
            //    else
            //    {
            //        if (m_cabinCalls.Count != 0)
            //        {
            //            return m_cabinCalls.Where(f => f > CurrentFloor).ToList().Min();
            //        }
            //    }
            //} else if (Direction == -1)
            //{

            //    var below = allCalls.Where(f => f < CurrentFloor).ToList();
            //    if (below.Count > 0)
            //        return below.Max(); // например, 1
            //}
            var hallabove = m_hallCalls.Where(f => f > CurrentFloor).ToList();
            var cabinabove = m_cabinCalls.Where(f => f > CurrentFloor).ToList();
            var hallbelow = m_hallCalls.Where(f => f < CurrentFloor).ToList();
            var cabinbelow = m_cabinCalls.Where(f => f < CurrentFloor).ToList();
            if (cabinbelow.Count > 0 && cabinabove.Count > 0)
            {
                return cabinbelow.Max();
            }
            if (hallabove.Count>0 && cabinabove.Count > 0)
            {
                var allCalls = m_hallCalls.Concat(m_cabinCalls).ToList();
                return allCalls.Max();
            }
            if (hallabove.Count>0 && cabinbelow.Count>0)
            {
                return cabinbelow.Max();
            }
            if (hallabove.Count>0 && cabinbelow.Count == 0)
            {
                return hallabove.Max();
            }
            if (hallabove.Count() + cabinbelow.Count() > 0)
            {
                var allCalls = m_hallCalls.Concat(m_cabinCalls).ToList();
                return allCalls.Max();
            }
            if (cabinabove.Count() > 0)
            {
                return cabinabove.Min();
            }
            if (hallbelow.Count() > 0)
            {
                return hallbelow.Max();
            }






            // Если есть вызовы с этажей и нажатия в кабине — берем самый дальний от текущего этажа,
            // чтобы сначала доехать до 7-го, а по пути вниз забрать с 5-го
            //var allCalls = m_hallCalls.Concat(m_cabinCalls).ToList();
            //if (allCalls.Count == 0)
            //    return 0;

            //// Сначала смотрим этажи выше текущего, если нет — ниже текущего
            //var above = allCalls.Where(f => f > CurrentFloor).ToList();
            //if (above.Count > 0)
            //    return above.Max(); // например, 7 (а не 5)

            //var below = allCalls.Where(f => f < CurrentFloor).ToList();
            //if (below.Count > 0)
            //    return below.Max(); // например, 1

            return 0;
        }

        private void CheckIntermediateStop()
        {
            if (Step != 2 || TargetFloor == 0)
                return;

            //// Когда едем вниз (Direction == -1), проверяем, нет ли промежуточного вызова с этажа (например, 5)
            //// между CurrentFloor и TargetFloor
            //if (Direction == -1)
            //{
            //    int intermediateHall = m_cabinCalls
            //        .Where(f => f < CurrentFloor && f > TargetFloor)
            //        .OrderByDescending(f => f)
            //        .FirstOrDefault();

            //    if (intermediateHall > 0)
            //    {
            //        TargetFloor = intermediateHall;
            //    }
            //}
            // Когда едем вверх (Direction == 1), проверяем промежуточные вызовы с этажа по пути вверх
            if (Direction == 1)
            {
                int intermediateHall = m_cabinCalls
                    .Where(f => f > CurrentFloor && f < TargetFloor)
                    .OrderBy(f => f)
                    .FirstOrDefault();

                if (intermediateHall > 0)
                {
                    TargetFloor = intermediateHall;
                }
            }
        }

        private void CalcProperties()
        {
            if (HallFloor != 0)
            {
                AddCall(m_hallCalls, HallFloor, ref HallLastPressed);
                HallFloor = 0;
            }

            if (CabinFloor != 0)
            {
                AddCall(m_cabinCalls, CabinFloor, ref CabinLastPressed);
                CabinFloor = 0;
            }

            switch (Step)
            {
                case 0: // Ожидание запроса
                    Direction = 0;
                    DoorTimer = 0;
                    TargetFloor = PickNextTargetFloor();

                    if (TargetFloor != 0)
                    {
                        Step = 1;
                    }
                    break;

                case 1: // Закрытие дверей
                    IsOpen = false;
                    Step = 2;
                    break;

                case 2: // Движение на 1 этаж за такт
                    TargetFloor = PickNextTargetFloor();
                    //CheckIntermediateStop();

                    if (CurrentFloor < TargetFloor)
                    {
                        Direction = 1;
                        CurrentFloor += 1;
                    }
                    else if (CurrentFloor > TargetFloor)
                    {
                        Direction = -1;
                        CurrentFloor -= 1;
                    }

                    if (CurrentFloor == TargetFloor)
                    {
                        Direction = 0;
                        // Удаляем текущий этаж из списков вызовов — здесь открываем двери
                        m_hallCalls.Remove(CurrentFloor);
                        m_cabinCalls.Remove(CurrentFloor);
                        DoorTimer = 0;
                        Step = 3;
                    }
                    break;

                case 3: // Открытие дверей (3 секунды)
                    IsOpen = true;
                    if (DoorTimer < 3)
                    {
                        DoorTimer += 1;
                    }
                    else
                    {
                        IsOpen = false;
                        DoorTimer = 0;
                        TargetFloor = 0;
                        Step = 0;
                    }
                    break;
            }

            int totalPending = m_hallCalls.Count + m_cabinCalls.Count;
            HallQueueCount = totalPending;
            CabinQueueCount = totalPending;
        }
    }

    #region BlockProperty Class
    /// <summary>
    /// The configuration for a property of a blockAddress.
    /// </summary>
    public class BlockProperty
    {
        public int Offset;
        public string Name;
        public NodeId DataType;
        public bool Writeable;
        public UnifiedAutomation.UaBase.Range Range;
    }
    #endregion

    #region BlockConfiguration Class
    /// <summary>
    /// The configuration for a blockAddress.
    /// </summary>
    public class BlockConfiguration
    {
        public int Address;
        public string Name;
        public int Type;
        public List<BlockProperty> Properties;
    }
    #endregion

    #region BlockType Class
    public static class BlockType
    {
        //public const int AirConditioner = 1;
        //public const int Furnace = 2;
        public const int Cabin = 1;
        public const int Door = 2;
        public const int FloorButton = 3;
    }
    #endregion
}
