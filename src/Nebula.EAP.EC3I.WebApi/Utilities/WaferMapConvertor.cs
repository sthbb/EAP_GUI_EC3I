/**************************************************************************
 *
 *  (c) Copyright 2007 AIM Systems, Inc. All rights reserved.
 *
 *  This software is proprietary to and embodies the confidential
 *  technology of AIM Systems, Inc. Possession, use, or copying of this
 *  software and media is authorized only pursuant to a valid written
 *  license from AIM Systems, Inc.
 *
 **************************************************************************/

using System;
using System.IO;


namespace Nebula.EAP.Core.Common.Utilities
{
    /// <summary>
    /// Class1俊 措茄 夸距 汲疙涝聪促.
    /// </summary>
    public class WaferMapConvertor
    {
        private string[,] m_SourceMap;
        private string[,] m_OddMap;
        private string[,] m_EvenMap;
        private string[,] m_ResultArrayMap;
        private string m_ResultStringMap;
        private string[,] m_BeforeArrayPRAXI;
        private string m_BeforeStringPRAXI;
        private int m_BINCount;
        private bool m_EvenRotation;
        private int m_Row;
        private int m_Col;
        private bool m_IsProcessed;
        private int m_PRAXI;
        private string m_TargetBIN;
        /// <summary>
        /// wafermap转化
        /// </summary>
        public WaferMapConvertor()
        {
            ClearWaferMap();
        }

        #region properties
        /// <summary>
        /// 
        /// </summary>
        public string[,] SourceMap {
            get {
                return m_SourceMap;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public string[,] ResultArrayMap {
            get {
                return m_ResultArrayMap;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public string ResultStringMap {
            get {
                return m_ResultStringMap;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public string[,] BeforeArrayPRAXI {
            get {
                return m_BeforeArrayPRAXI;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public string BeforeStringPRAXI {
            get {
                return m_BeforeStringPRAXI;
            }
        }
        /// <summary>
        /// 旋转角度
        /// </summary>
        public bool EvenRotation {
            get {
                return m_EvenRotation;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public int BINCount {
            get {
                return m_BINCount;
            }
        }
        /// <summary>
        /// 行
        /// </summary>
        public int Row {
            get {
                return m_Row;
            }
        }
        /// <summary>
        /// 列
        /// </summary>
        public int Col {
            get {
                return m_Col;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public bool IsProcessed {
            get {
                return m_IsProcessed;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public string TargetBIN {
            get {
                return m_TargetBIN;
            }
        }

        #endregion


        /// <summary>
        /// 把WaferMap data以array形态保存
        /// </summary>
        /// <param name="theWaferMap"></param>
        /// <param name="theRow"></param>
        /// <param name="theCol"></param>
        /// <param name="theREFPX"></param>
        /// <param name="theREFPY"></param>
        public void SetSourceMap(string theWaferMap, int theRow, int theCol, string theREFPX, string theREFPY)
        {
            int Count = 0;

  
            theWaferMap = theWaferMap.Replace("\n", "");
            theWaferMap = theWaferMap.Replace("\r", "");
            m_SourceMap = new string[theRow, theCol];

            for (int i = 0; i < theRow; i++)
            {
                for (int j = 0; j < theCol; j++)
                {
                    m_SourceMap[i, j] = theWaferMap.Substring(Count, 1);
                    Count++;
                }
            }

            if (theREFPX != "" && theREFPY != "")
            {
                int REFPX = int.Parse(theREFPX);
                int REFPY = int.Parse(theREFPY);

                REFPX = -REFPX;

                m_TargetBIN = m_SourceMap[REFPY, REFPX];
                m_SourceMap[REFPY, REFPX] = "*";
            }

            m_BINCount = Count;
            m_EvenMap = m_SourceMap;
            m_OddMap = new string[theCol, theRow];
        }

        /// <summary>
        /// 根据Rotation Count, soruce wafermap array旋转
        /// </summary>
        /// <param name="theRow"></param>
        /// <param name="theCol"></param>
        /// <param name="theRotationCount"></param>
        /// <param name="thePRAXI"></param>
        /// <returns></returns>

        public string GetWaferMap(int theRow, int theCol, int theRotationCount, string thePRAXI)
        {
            int Rows;
            int Cols;
            m_PRAXI = int.Parse(thePRAXI);

            m_EvenRotation = ((theRotationCount % 2) == 0);      //	娄荐 雀傈牢啊?

            bool IsEven = false;
            for (int Count = 1; Count <= theRotationCount; Count++)
            {
                IsEven = ((Count % 2) == 0);
                Cols = (IsEven) ? theCol : theRow;
                Rows = (IsEven) ? theRow : theCol;

                for (int i = 0; i < Rows; i++)
                {
                    for (int j = 0; j < Cols; j++)
                    {
                        if (IsEven)
                            m_EvenMap[i, j] = m_OddMap[Cols - j - 1, i];
                        else
                            m_OddMap[i, j] = m_EvenMap[Cols - j - 1, i];
                    }
                }
            }

            //	WaferMap 旋转
            m_Row = (m_EvenRotation) ? theRow : theCol;
            m_Col = (m_EvenRotation) ? theCol : theRow;
            m_IsProcessed = true;
            m_BeforeArrayPRAXI = (m_EvenRotation) ? m_EvenMap : m_OddMap;
            m_BeforeStringPRAXI = ConvertToStringMap(m_BeforeArrayPRAXI);

            //	praxi 反应 
            m_ResultArrayMap = MakeWaferMapByPRAXI(m_BeforeArrayPRAXI, m_BeforeStringPRAXI);
            m_ResultStringMap = ConvertToStringMap(m_ResultArrayMap);

            return m_ResultStringMap;
        }

        /// <summary>
        /// ArrayMap 形态转换成 StringMap形态
        /// </summary>
        /// <param name="theArrayMap"></param>
        /// <returns></returns>
        private string ConvertToStringMap(string[,] theArrayMap)
        {
            System.Text.StringBuilder Result = new System.Text.StringBuilder();

            for (int i = 0; i < m_Row; i++)
            {
                for (int j = 0; j < m_Col; j++)
                {
                    if (m_EvenRotation)
                    {
                        Result.Append(theArrayMap[i, j]);
                    }
                    else
                        Result.Append(theArrayMap[i, j]);
                }
            }

            return Result.ToString();
        }

        /// <summary>
        /// 以旋转好的 wafer map data, 根据PRAXI变更 (0 ~ 7)
        /// </summary>
        /// <param name="theArrayMap"></param>
        /// <param name="theStringMap"></param>
        /// <returns></returns>
        private string[,] MakeWaferMapByPRAXI(string[,] theArrayMap, string theStringMap)
        {
            string[,] WaferMapData = new string[m_Row, m_Col];

            switch (m_PRAXI)
            {
                case 0:
                    WaferMapData = theArrayMap;
                    break;
                case 1:
                    {
                        for (int i = 0; i < m_Row; i++)
                        {
                            for (int j = 0; j < m_Col; j++)
                                WaferMapData[i, j] = theArrayMap[i, m_Col - j - 1];
                        }
                        break;
                    }
                case 2:
                    {
                        for (int i = 0; i < m_Row; i++)
                        {
                            for (int j = 0; j < m_Col; j++)
                                WaferMapData[i, j] = theArrayMap[m_Row - i - 1, j];
                        }
                        break;
                    }
                case 3:
                    {
                        for (int i = 0; i < m_Row; i++)
                        {
                            for (int j = 0; j < m_Col; j++)
                                WaferMapData[i, j] = theArrayMap[m_Row - i - 1, m_Col - j - 1];
                        }
                        break;
                    }
                case 4:
                    {
                        for (int i = 0; i < m_Row; i++)
                        {
                            for (int j = 0; j < m_Col; j++)
                                WaferMapData[i, j] = theStringMap[j * m_Row + i].ToString();
                        }
                        break;
                    }
                case 5:
                    {
                        for (int i = 0; i < m_Row; i++)
                        {
                            for (int j = 0; j < m_Col; j++)
                                WaferMapData[m_Row - i - 1, j] = theStringMap[j * m_Row + i].ToString();
                        }
                        break;
                    }
                case 6:
                    {
                        for (int i = 0; i < m_Row; i++)
                        {
                            for (int j = 0; j < m_Col; j++)
                                WaferMapData[i, m_Col - j - 1] = theStringMap[j * m_Row + i].ToString();
                        }
                        break;
                    }
                case 7:
                    {
                        for (int i = 0; i < m_Row; i++)
                        {
                            for (int j = 0; j < m_Col; j++)
                                WaferMapData[m_Row - i - 1, m_Col - j - 1] = theStringMap[j * m_Row + i].ToString();
                        }
                        break;
                    }
                default:
                    WaferMapData = theArrayMap;
                    break;
            }

            return WaferMapData;
        }
        /// <summary>
        /// 
        /// </summary>
        public void ClearWaferMap()
        {
            m_SourceMap = null;
            m_OddMap = null;
            m_EvenMap = null;
            m_ResultArrayMap = null;
            m_ResultStringMap = "";
            m_BeforeArrayPRAXI = null;
            m_BeforeStringPRAXI = "";
            m_BINCount = 0;
            m_EvenRotation = true;
            m_Row = 0;
            m_Col = 0;
            m_IsProcessed = false;
            m_PRAXI = 0;
            m_TargetBIN = "";
        }


        /// <summary>
        /// STRP计算
        /// </summary>
        /// <param name="theWaferMap"></param>
        /// <param name="theBCEQU"></param>
        /// <param name="theRow"></param>
        /// <param name="theCol"></param>
        /// <param name="thePRAXI"></param>
        /// <param name="theORLOC"></param>
        /// <returns></returns>
        public string GetWafermapSTRP(string theWaferMap, string theBCEQU, int theRow, int theCol, string thePRAXI, string theORLOC)
        {
            string theSTRP = string.Empty;
            string[,] tempMap = new string[theRow, theCol];
            int Count = 0;
            int theSTRPx = 0;
            int theSTRPy = 0;
            try
            {
                for (int i = 0; i < theRow; i++)
                {
                    for (int j = 0; j < theCol; j++)
                    {
                        tempMap[i, j] = theWaferMap.Substring(Count, 1);
                        Count++;
                    }
                }
                switch (theORLOC)
                {
                    case "0":   //center
                        break;
                    case "1":   //upper right
                        for (int y = 0; y < theRow; y++)
                        {
                            for (int x = 0; x < theCol; x++)
                            {
                                if (tempMap[x, y] == theBCEQU)
                                {
                                    theSTRPx = 0 - (theCol - 1) + x;
                                    theSTRPy = 0 - y;
                                    break;
                                }
                            }
                        }
                        break;
                    case "2":   //upper left
                        for (int y = 0; y < theRow; y++)
                        {
                            for (int x = 0; x < theCol; x++)
                            {
                                if (tempMap[x, y] == theBCEQU)
                                {
                                    theSTRPx = x;
                                    theSTRPy = 0 - y;
                                    break;
                                }
                            }
                        }
                        break;
                    case "3":   //lower left
                        for (int y = 0; y < theRow; y++)
                        {
                            for (int x = 0; x < theCol; y++)
                            {
                                if (tempMap[x, y] == theBCEQU)
                                {
                                    theSTRPx = x;
                                    theSTRPy = theRow - 1 - y;
                                    break;
                                }
                            }
                        }
                        break;
                    case "4":   //lower right
                        for (int y = 0; y < theRow; y++)
                        {
                            for (int x = 0; x < theCol; x++)
                            {
                                if (tempMap[x, y] == theBCEQU)
                                {
                                    theSTRPx = 0 - (theCol - 1) + x;
                                    theSTRPy = theRow - 1 - y;
                                }
                            }
                        }
                        break;
                }
                theSTRP = theSTRPx + "," + theSTRPy;
            }
            catch(Exception e)
            {
                return e.Message;
            }
            return theSTRP;
        }
    }
}
