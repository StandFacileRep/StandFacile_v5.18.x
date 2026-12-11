/*****************************************************************************
	NomeFile : StandCommonSrc/Printer_Windows.cs
    Data	 : 10.10.2026
	Autore   : Mauro Artuso

	Descrizione :
	Questo file contiene la classe per la gestione della stampante
	Windows generica mediante Canvas ed installata con il suo driver

    con carta A4 tutte le stampe sono incluse nella Receipt

  	consigliato Soft Font Lucida Console, size 12

    stampante pdf 210mm = 8,27"  * 600 dpi = 4958px di larghezza
                  297mm = 11,69" * 600 dpi = 7016px di lunghezza

    STAMPANTE_TM_T88            : 180dpi, carta 80mm 521 dot
    STAMPANTE_TM_L90            : 203dpi, carta 80mm 640 dot
    STAMPANTE_VRETTI_POS-80C    : 203dpi, carta 72mm 576 dot
    
    dpi = dotNum*25.4/paperWidth

    in*dpi = px;
    mm*dpi = px*25.4

    25.4mm = 100gu  1mm = 100/25.4gu = 3.937gu
****************************************************************************/

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Printing;
using System.Threading;

using static StandCommonFiles.CommonCl;
using static StandCommonFiles.ComDef;

using StandFacile;
using static StandFacile.glb;
using static StandFacile.Config;



#if STAND_CUCINA
using static StandFacile.Define; // serve a StandCucina
#else
using static StandFacile.dBaseIntf;
#endif

namespace StandCommonFiles
{
    class Printer_Windows
    {
#pragma warning disable IDE0044
#pragma warning disable IDE0059
#pragma warning disable IDE1006

        const int BARCODE_HEIGHT = 100;
        //const String WIDE_CONST_STRING = "*********_*********_********";

        const float PAGE_VERT_SIZE_PERC1 = 0.55f;
        const float PAGE_VERT_SIZE_PERC2 = 0.75f;

        static bool _bIsDati, _bIsTicket;
        static bool _bLogoCheck_T, _bLogoCheck_B;
        static bool _bTicketNumFound;
        static bool _bSkipNumeroScontrino, _bLogoPrinted_T, _bLogoPrinted_B;

        static bool _bCassaInline;
        static int _iInitialRowsToAdd, _finalRowsToAdd;


        /// <summary>se true evita la stampa dello scontrino</summary>
        static bool _bPaperIsA4 = false;
        static bool _bPageContinueSameHorPos;

#if STANDFACILE
        /// <summary>imposta l'intervallo tra le stampe</summary>
        static int iPrint_WaitInterval = 200;
#endif

        static float _fLeftMargin, _fLogoCenter, _fLeftMarginBk;
        static float _fCanvasVertPos, _fCanvasVertPos_Q4;

        static int _iGruppoStampa;

        static Char[] _cCategoriaStampa = { '9', '9' };
        static String _sDataStr = "";
        static String _sOrdineNum = "";

        static TErrMsg _WrnMsg;

        static float _fLogo_T_LeftMargin, _fLogo_T_LeftMarginBk;
        static float _fLogo_B_LeftMargin, _fLogo_B_LeftMarginBk;
        static float _fFont_HSize;

        static Image _img_T, _img_B;

        static Font _printFont = new Font("Lucida Console", 10.25f, FontStyle.Regular);
        static Font _LogoFont = new Font("Lucida Console", 10.25f, FontStyle.Regular);

        static StreamReader _fileToPrint;

        static TWinPrinterParams _sWinPrinterParams;
        static String _sFileToPrintParam;

        // imposta i margini di stampa altrimenti il default è 1 pollice
        static readonly Margins margins = new Margins(0, 0, 20, 20);

        /// <summary>
        /// variabile per gestione zoom scontrino largo 32/28 caratteri rispetto alle copie che non hanno prezzi<br/>
        /// vale 1.0f per larghezza di 28 caratteri
        /// </summary>
        static float _fReceiptVsCopyZoom;
        static float _fHZoom, _fVZoom;
        static float _fH_px_to_gu, _fV_px_to_gu; // conversion between pixels and graph units

        const float _mm_to_gu = 0.3937f; // corrisponde a 0.1mm

        static string sPrevPrinter, sMsgPrinter;

        /****************************************************
            STAMPA su stampante gestita da driver windows
         ****************************************************/
        public static void PrintFile(String sFileToPrintParam)
        {
            PrintFile(sFileToPrintParam, sGlbWinPrinterParams, NUM_SEP_PRINT_GROUPS); // OK
        }

        /// <summary>
        ///  STAMPA su stampante gestita da driver windows,<br/>
        ///  diversa per le 10 copie + scontrino principale + riepilogo + messaggi<br/>
        ///  iPrinterIndex da 0 a NUM_SEP_PRINT_GROUPS - 1   identifica stampante copie,<br/>
        ///  iPrinterIndex == NUM_SEP_PRINT_GROUPS      identifica stampante Receipt,<br/>
        ///  iPrinterIndex == NUM_SEP_PRINT_GROUPS + 1  identifica stampante Riepilogo,<br/>
        ///  iPrinterIndex == NUM_SEP_PRINT_GROUPS + 2  identifica stampante Messaggi
        /// </summary>
        public static void PrintFile(String sFileToPrintParam, TWinPrinterParams sWinPrinterParams, int iPrinterIndex, string sPrinterNameParam = "")
        {
            int iPos;
            string sTmp, sFileName;

            _bIsDati = false;
            _bIsTicket = false;
            _bLogoCheck_T = true;
            _bLogoCheck_B = true;

            _fReceiptVsCopyZoom = 1.0f;

            _fLeftMarginBk = 0;
            _fCanvasVertPos_Q4 = 0;

            _fLogo_T_LeftMargin = 0;
            _fLogo_B_LeftMargin = 0;

            // init
            _sOrdineNum = "0123"; // per sampleText
            _sDataStr = GetActualDate().ToString("ddMMyy");

            _sWinPrinterParams = sWinPrinterParams;
            _sFileToPrintParam = sFileToPrintParam;

            sFileName = Path.GetFileName(_sFileToPrintParam);

            _img_T = WinPrinterDlg._rWinPrinterDlg.GetWinPrinterLogo(true);
            _img_B = WinPrinterDlg._rWinPrinterDlg.GetWinPrinterLogo(false);

            _iGruppoStampa = 0;

            _bCassaInline = IsBitSet(SF_Data.iGenericPrintOptions, (int)GEN_PRINTER_OPTS.BIT_CASSA_INLINE);

            _iInitialRowsToAdd = GetNumberOfSetBits(SF_Data.iGenericPrintOptions, (int)GEN_PRINTER_OPTS.BIT_EMPTY_ROWS_INITIAL, 4);
            _finalRowsToAdd = GetNumberOfSetBits(SF_Data.iGenericPrintOptions, (int)GEN_PRINTER_OPTS.BIT_EMPTY_ROWS_FINAL, 4);

            if (sFileName.Contains("_TT") || sFileName.Contains("_TN"))
            {
#if STANDFACILE || STAND_MONITOR
                // categorie in fase di emissione ordine
                if (IsBitSet(SF_Data.iStatusReceipt, (int)STATUS_FLAGS.BIT_CARICATO_DA_WEB))
                {
                    _iGruppoStampa = NUM_WEB_SALE_GRP;
                }
#endif
                if (sFileName.Contains("_TT"))
                {
                    _bIsTicket = true;

                    _bTicketNumFound = false; // forza ricerca stringa

                    _fReceiptVsCopyZoom = 28.0f / 32.0f;
                }
                else // copia locale
                {
                    if (IsBitSet(SF_Data.iLocalCopyOptions, (int)LOCAL_COPIES_OPTS.BIT_PRICE_PRINT_ON_COPIES_REQUIRED))
                        _fReceiptVsCopyZoom = 28.0f / 32.0f;

                    _bTicketNumFound = true; // necessario nella copia Receipt NoPrices
                }
            }
            else if (sFileName.Contains("_CT") || sFileName.Contains("CT_")) // copia in rete
            {
                _bTicketNumFound = false;

                iPos = sFileName.IndexOf("_G");

                _iGruppoStampa = Convert.ToInt32(sFileName[iPos + 2]) - 48;
            }
            else if (sFileName.Contains(NOME_FILE_SAMPLE_TEXT) || sFileName.Contains("_Msg"))
            {
                _bTicketNumFound = true;
                _fReceiptVsCopyZoom = 28.0f / 32.0f;
            }
            else
            {
                _bLogoCheck_T = false;
                _bLogoCheck_B = false;
            }

#if STANDFACILE || STAND_MONITOR

            //numero di colonne ridotto -> font più grande
            if (_sFileToPrintParam.Contains(NOME_FILE_STAMPA_LOC_TMP) || _sFileToPrintParam.Contains(NOME_FILE_STAMPA_LOC_RID_TMP) ||
                _sFileToPrintParam.Contains("_Dati") || _sFileToPrintParam.Contains("Listino"))
            {
                _bIsDati = true;

                //numero di colonne ridotto -> font più grande
                if (_sFileToPrintParam.Contains(NOME_FILE_STAMPA_LOC_RID_TMP))
                    _fReceiptVsCopyZoom = 30.0f / 32.0f;
                else
                    _fReceiptVsCopyZoom = 26.0f / 32.0f;
            }
#endif

            // String sTmpFormat = String.Format("{0,2:D2}", _iGruppoStampa);
            _cCategoriaStampa[0] = String.Format("{0,2:D2}", _iGruppoStampa)[0];
            _cCategoriaStampa[1] = String.Format("{0,2:D2}", _iGruppoStampa)[1];

            try
            {
                // corretto aprire qui il file in caso di stampa su più pagine
                if (File.Exists(_sFileToPrintParam))
                    _fileToPrint = File.OpenText(_sFileToPrintParam);
                else
                    return;

                Logger.Info("Printer_Windows : inizio stampa di " + _sFileToPrintParam);

                // ciclo esterno per consentire i tagli intermedi
                while (!_fileToPrint.EndOfStream)
                {
                    PrintDocument pd = new PrintDocument();

                    pd.DocumentName = Path.GetFileName(_sFileToPrintParam);
                    pd.DefaultPageSettings.Margins = margins;

                    Logger.Info("Printer_Windows : dopo new PrintDocument()");

                    if (String.IsNullOrEmpty(sPrinterNameParam))
                    {
                        if (iPrinterIndex == NUM_SEP_PRINT_GROUPS + 2)  // stampa Messaggi
                            pd.PrinterSettings.PrinterName = _sWinPrinterParams.sMsgPrinterModel;
                        else if (iPrinterIndex == NUM_SEP_PRINT_GROUPS + 1) // stampa Riepilogo
                            pd.PrinterSettings.PrinterName = _sWinPrinterParams.sSumPrinterModel;
                        else if (iPrinterIndex == (NUM_SEP_PRINT_GROUPS)) // stampa Tickets
                            pd.PrinterSettings.PrinterName = _sWinPrinterParams.sRcpPrinterModel;
                        else
                            pd.PrinterSettings.PrinterName = _sWinPrinterParams.sPrinterModel[iPrinterIndex];
                    }
                    else
                        pd.PrinterSettings.PrinterName = sPrinterNameParam; // serve alle prove di stampa

                    sMsgPrinter = String.Format("{0}, index: {1}", pd.PrinterSettings.PrinterName, iPrinterIndex);

                    /******************************************************** 
                     *   evita errore con alcune stampanti come doPDF 10
                     ********************************************************/
                    if ((pd.PrinterSettings.DefaultPageSettings.PrinterResolution.Y == 0) && (pd.PrinterSettings.DefaultPageSettings.PrinterResolution.X > 0))
                    {
                        _fH_px_to_gu = 100.0f / pd.PrinterSettings.DefaultPageSettings.PrinterResolution.X;
                        _fV_px_to_gu = _fH_px_to_gu;

                        _fHZoom = (pd.PrinterSettings.DefaultPageSettings.PrinterResolution.X / 180.0f) * (_sWinPrinterParams.iLogoZoomValue / 100.0f);
                        _fVZoom = _fHZoom;

                        if (sPrevPrinter != pd.PrinterSettings.PrinterName)
                        {
                            sMsgPrinter = pd.PrinterSettings.PrinterName;
                            sTmp = String.Format("Printer_Windows Y0: {0}", _fH_px_to_gu);
                            Logger.Info(sTmp);
                        }
                    }
                    else if ((pd.PrinterSettings.DefaultPageSettings.PrinterResolution.X == 0) && (pd.PrinterSettings.DefaultPageSettings.PrinterResolution.Y > 0))
                    {
                        _fV_px_to_gu = 100.0f / pd.PrinterSettings.DefaultPageSettings.PrinterResolution.Y;
                        _fH_px_to_gu = _fV_px_to_gu;

                        _fVZoom = (pd.PrinterSettings.DefaultPageSettings.PrinterResolution.Y / 180.0f) * (_sWinPrinterParams.iLogoZoomValue / 100.0f);
                        _fHZoom = _fVZoom;

                        if (sPrevPrinter != pd.PrinterSettings.PrinterName)
                        {
                            sMsgPrinter = pd.PrinterSettings.PrinterName;
                            sTmp = String.Format("Printer_Windows X0: {0}", _fV_px_to_gu);
                            Logger.Info(sTmp);
                        }
                    }
                    else
                    {
                        // vanno dopo l'attribuzione del nome della stampante
                        // conversioni da pixel a graphic unit = pixel/pollice * 100 cioè centesimi di pollice
                        if (pd.PrinterSettings.DefaultPageSettings.PrinterResolution.Kind == PrinterResolutionKind.Custom)
                        {
                            _fH_px_to_gu = 100.0f / pd.PrinterSettings.DefaultPageSettings.PrinterResolution.X;
                            _fV_px_to_gu = 100.0f / pd.PrinterSettings.DefaultPageSettings.PrinterResolution.Y;

                            // Zoom da applicare ai pixels, 1 = stessa risoluzione della TM-T88IV
                            _fHZoom = (pd.PrinterSettings.DefaultPageSettings.PrinterResolution.X / 180.0f) * (_sWinPrinterParams.iLogoZoomValue / 100.0f);
                            _fVZoom = (pd.PrinterSettings.DefaultPageSettings.PrinterResolution.Y / 180.0f) * (_sWinPrinterParams.iLogoZoomValue / 100.0f);
                        }
                        else if (pd.PrinterSettings.DefaultPageSettings.PrinterResolution.Kind == PrinterResolutionKind.High)
                        {
                            _fH_px_to_gu = 100.0f / 203.0f;
                            _fV_px_to_gu = 100.0f / 203.0f;

                            _fHZoom = (203 / 180.0f) * (_sWinPrinterParams.iLogoZoomValue / 100.0f);
                            _fVZoom = (203 / 180.0f) * (_sWinPrinterParams.iLogoZoomValue / 100.0f);
                        }
                        else
                        {
                            _fH_px_to_gu = 100.0f / 180.0f;
                            _fV_px_to_gu = 100.0f / 180.0f;

                            _fHZoom = _sWinPrinterParams.iLogoZoomValue / 100.0f;
                            _fVZoom = _sWinPrinterParams.iLogoZoomValue / 100.0f;
                        }

                    }

                    // controlla se la carta è di tipo A4
                    _bPaperIsA4 = (pd.PrinterSettings.DefaultPageSettings.PaperSize.Kind == PaperKind.A4);

                    // controllo sullo zoom
                    if (_fHZoom < 0.5f) _fHZoom = 0.5f;
                    if (_fVZoom < 0.5f) _fVZoom = 0.5f;

                    if (_bIsDati)
                    {
                        _printFont = new Font(_sWinPrinterParams.sRepFontType, _sWinPrinterParams.fRepFontSize * (_sWinPrinterParams.iRepZoomValue / 100.0f) * _fReceiptVsCopyZoom, _sWinPrinterParams.sRepFontStyle);
                        _fLeftMargin = _sWinPrinterParams.iRepLeftMargin * _mm_to_gu;

                        _LogoFont = _printFont;
                    }
                    else
                    {
                        _printFont = new Font(_sWinPrinterParams.sTckFontType, _sWinPrinterParams.fTckFontSize * (_sWinPrinterParams.iTckZoomValue / 100.0f) * _fReceiptVsCopyZoom, _sWinPrinterParams.sTckFontStyle);

                        _fLeftMargin = _sWinPrinterParams.iTckLeftMargin * _mm_to_gu;

#if STANDFACILE
                        // considera solo il Font per la Receipt in modo da non avere poi differenze con le copie
                        if (_bIsTicket)
                            _LogoFont = _printFont;
#else
                        _LogoFont = _printFont;
#endif
                    }

                    _fLogoCenter = _sWinPrinterParams.iLogoCenter * _mm_to_gu;
                    _bPageContinueSameHorPos = false;

                    // controlli sul Logo Top
                    if (String.IsNullOrEmpty(_sWinPrinterParams.sLogoName_T))
                        _bLogoCheck_T = false;
                    else
                    {
                        // verifica che esista anche il nome del file Logo
                        if ((_sWinPrinterParams.iLogoWidth_T < 50) || (_sWinPrinterParams.iLogoWidth_T > (LOGO_WIDTH + 100)) ||
                           (_sWinPrinterParams.iLogoHeight_T < 50) || (_sWinPrinterParams.iLogoHeight_T > (LOGO_HEIGHT + 100)))
                            _bLogoCheck_T = false;
                    }

                    // controlli sul Logo Bottom
                    if (String.IsNullOrEmpty(_sWinPrinterParams.sLogoName_B))
                        _bLogoCheck_B = false;
                    else
                    {
                        // verifica che esista anche il nome del file Logo
                        if ((_sWinPrinterParams.iLogoWidth_B < 50) || (_sWinPrinterParams.iLogoWidth_B > (LOGO_WIDTH + 100)) ||
                           (_sWinPrinterParams.iLogoHeight_B < 50) || (_sWinPrinterParams.iLogoHeight_B > (LOGO_HEIGHT + 100)))
                            _bLogoCheck_B = false;
                    }

                    if (sPrevPrinter != pd.PrinterSettings.PrinterName)
                    {
                        sTmp = String.Format("Printer_Windows : PrinterResolution.Kind = {0}", (int)pd.PrinterSettings.DefaultPageSettings.PrinterResolution.Kind);
                        Logger.Info(sTmp);

                        sTmp = String.Format("Printer_Windows : _fH_px_to_gu = {0}, _fV_px_to_gu = {1}", _fH_px_to_gu, _fV_px_to_gu);
                        Logger.Info(sTmp);
                        sTmp = String.Format("Printer_Windows : iTckFontSize = {0}, _fLeftMargin = {1}, _fLogoCenter = {2}", _sWinPrinterParams.fTckFontSize, _fLeftMargin, _fLogoCenter);
                        Logger.Info(sTmp);
                        sTmp = String.Format("Printer_Windows : _fHZoom = {0}, _fVZoom = {1}", _fHZoom, _fVZoom);
                        Logger.Info(sTmp);

                        sMsgPrinter = pd.PrinterSettings.PrinterName;
                        sTmp = String.Format("Printer_Windows nome stampante: {0}", pd.PrinterSettings.PrinterName);
                        Logger.Info(sTmp);

                        sPrevPrinter = pd.PrinterSettings.PrinterName;
                    }

                    // non stampa la Receipt
                    if (_bIsTicket && CheckService(CFG_COMMON_STRINGS._SKIP_STAMPA_RCP))
                    {
                        break;
                    }
                    else
                    {
                        pd.PrintPage += new PrintPageEventHandler(pd_PrintPage);

                        Logger.Info("Printer_Windows : prima di PrintPage");

                        // stampa
                        pd.Print();

                        Logger.Info("Printer_Windows : dopo PrintPage");
                    }
                } // end while()

                _fileToPrint.Close();

#if STANDFACILE

                if (CheckService(CFG_COMMON_STRINGS._SKIP_RCP_NUM))
                    _bSkipNumeroScontrino = true;

                if (sConfig.iPrintInterval > 200)
                    iPrint_WaitInterval = sConfig.iPrintInterval;

                if (!CheckService(Define.CFG_SERVICE_STRINGS._AUTO_SEQ_TEST))
                    Thread.Sleep(iPrint_WaitInterval);
#endif

                Logger.Info("Printer_Windows : file Close");
                //throw new System.InvalidOperationException("Prova null");
            }

            catch (Exception ex)
            {
                _fileToPrint.Close();

                sTmp = String.Format("Printer_Windows : {0}", ex.ToString());
                Logger.Info(sTmp);

                _WrnMsg.sMsg = sMsgPrinter;
                _WrnMsg.iErrID = WRN_STF;
                WarningManager(_WrnMsg);
            }
        }

        // The PrintPage event is raised for each page to be printed.
        private static void pd_PrintPage(object sender, PrintPageEventArgs ev)
        {
            bool bLogoRequested_T, bLogoRequested_B, bBarcodeRequested;
            int i, iPos1, iPos2, iA4_PrintStatus;

            Graphics pg = ev.Graphics;

            //pg.PageUnit = GraphicsUnit.Display;

            // necessaria per velocizzare la stampa dato che la lettura di 
            // ev.PageSettings.PaperSize.Height è piuttosto lenta
            int iPaperSizeHeight = ev.PageSettings.PaperSize.Height;

            float fBC_LeftMargin, fBC_Height, fBC_Zoom;

            string sTmp, sInStr;
            String sBarcode;

            // char width in pixels 15.55
            //_fFont_HSize = pg.MeasureString("0123456789abcdefghilMNOPQRSTUVZY", _printFont).Width / 32 * 1.22f;
            //SizeF textSize = pg.MeasureString("0123456789abcdefghilMNOPQRSTUVZY", _printFont);
            //_fFont_HSize = (textSize.Width / 32) * 1.22f;

            // char width in pixels
            _fFont_HSize = pg.MeasureString("W", _printFont).Width * 1.22f;
            // _fFont_HSize = ev.MarginBounds.Width / (32.0f * _fH_px_to_gu);

            //i = (int)pg.PageUnit;
            //i = (int)pg.PageScale;

            // inizializzazione posizionamento e init Bk
            _fCanvasVertPos = ev.PageSettings.Margins.Top;
            _fLeftMarginBk = _fLeftMargin;

            _fLogo_T_LeftMarginBk = _fLogo_T_LeftMargin;
            _fLogo_B_LeftMarginBk = _fLogo_B_LeftMargin;

            iA4_PrintStatus = 0;

            for (i = -1; i < _iInitialRowsToAdd; i++) // N righe di inizio stampa
                PrintCanvas(pg, "");

            while ((_fCanvasVertPos < iPaperSizeHeight) && ((sInStr = _fileToPrint.ReadLine()) != null))
            {
                if (!String.IsNullOrEmpty(sInStr) && (sInStr.IndexOf(_LOGO_T) != -1) || (sInStr.IndexOf(_LOGO) != -1))
                {
                    bLogoRequested_T = true;

                    sInStr = _fileToPrint.ReadLine();
                }
                else
                    bLogoRequested_T = false;

                if (!String.IsNullOrEmpty(sInStr) && (sInStr.IndexOf(_LOGO_B) != -1))
                {
                    bLogoRequested_B = true;

                    sInStr = _fileToPrint.ReadLine();
                }
                else
                    bLogoRequested_B = false;

                if (!String.IsNullOrEmpty(sInStr) && (sInStr.IndexOf(_BARCODE) != -1))
                {
                    bBarcodeRequested = true;

                    sInStr = _fileToPrint.ReadLine();
                }
                else
                    bBarcodeRequested = false;

                /*************************************
                 *        Stampa del Logo Top
                 *************************************/
                if (_bLogoCheck_T && bLogoRequested_T)
                {
                    _fLogo_T_LeftMargin = _fLogoCenter + (ev.MarginBounds.Width / _fH_px_to_gu - _img_T.Size.Width * _fHZoom) * _fH_px_to_gu / 2.0f;

                    if (_fLogo_T_LeftMargin < 0)
                        _fLogo_T_LeftMargin = _fLogoCenter;

                    RectangleF imageRect = new RectangleF(_fLogo_T_LeftMargin, _fCanvasVertPos, _img_T.Size.Width * _fHZoom * _fH_px_to_gu,
                                                            _img_T.Size.Height * _fVZoom * _fV_px_to_gu);

                    pg.DrawImage(_img_T, imageRect);

                    _fCanvasVertPos += _img_T.Size.Height * _fVZoom * _fV_px_to_gu;

                    PrintCanvas(pg, "");

                    if (!_bLogoPrinted_T)
                    {
                        _bLogoPrinted_T = true;

                        sTmp = String.Format("Printer_Windows Logo: {0:0.00}, {1:0.00}, {2:0.00}, {3:0.00}", _fLogo_T_LeftMargin, _fCanvasVertPos,
                                                _img_T.Size.Width * _fHZoom * _fH_px_to_gu, _img_T.Size.Height * _fVZoom * _fV_px_to_gu);
                        Logger.Info(sTmp);
                    }
                }


                /*************************************
                 * 		   Stampa del testo
                 *************************************/
                //PrintCanvas(ev, "#########_#########_########");

                //Console.WriteLine(String.Format("Printer Win: current position = {0}", _lFileCursor));
                if (!String.IsNullOrEmpty(sInStr))
                    iPos1 = sInStr.IndexOf(_RECEIPT_NUM); // strLenght = 5 attenzione alla corrispondenza stringa !
                else
                    iPos1 = -1;

                if (!String.IsNullOrEmpty(sInStr))
                    iPos2 = sInStr.IndexOf(_RECEIPT_CUSTOMER_COPY);
                else
                    iPos2 = -1;

                // costruzione Num. scontrino per Barcode
                if (iPos1 != -1)
                {
                    sTmp = sInStr.Substring(iPos1 + _RECEIPT_NUM.Length);
                    sTmp = sTmp.Trim();

                    _sOrdineNum = String.Format("{0:d4}", Convert.ToInt32(sTmp));
                    _bTicketNumFound = true;

                    // passa a FontStyle.Bold
                    sInStr = sInStr.Trim();

                    Font boldFont;

                    if (sInStr.Length < _RECEIPT_NUM.Length + 6)
                        boldFont = new Font(_printFont.FontFamily, _printFont.Size * 1.36f, FontStyle.Bold);
                    else if (_bIsTicket)
                        boldFont = new Font(_printFont.FontFamily, _printFont.Size * 1.36f, FontStyle.Bold);
                    else
                        boldFont = new Font(_printFont.FontFamily, _printFont.Size * 1.12f, FontStyle.Bold);

                    SizeF sz = pg.MeasureString(sInStr, boldFont);

                    float f_centerMargin = (ev.MarginBounds.Width - sz.Width) / 2;

                    if (!_bSkipNumeroScontrino)
                    {
                        pg.DrawString(sInStr, boldFont, Brushes.Black, f_centerMargin, _fCanvasVertPos);
                        _fCanvasVertPos += boldFont.GetHeight(pg);
                    }
                }
                // COPIA CLIENTE
                else if (iPos2 != -1)
                {
                    // passa a FontStyle.Bold
                    sInStr = sInStr.Trim();

                    Font boldFont;

                    boldFont = new Font(_printFont.FontFamily, _printFont.Size * 1.36f, FontStyle.Bold);

                    SizeF sz = pg.MeasureString(sInStr, boldFont);

                    float f_centerMargin = (ev.MarginBounds.Width - sz.Width) / 2;

                    pg.DrawString(sInStr, boldFont, Brushes.Black, f_centerMargin, _fCanvasVertPos);
                    _fCanvasVertPos += boldFont.GetHeight(pg);
                }
                else
                {
                    // elimina Keywords Prezzi
                    if (_bIsDati && (sInStr.Length > 2))
                    {
                        if ((sInStr[0] == '#') && (sInStr[1] == 'L') && (sInStr[2] == 'F'))// Line Feed multipli
                        {
                            _fileToPrint.ReadLine();

                            sInStr = _fileToPrint.ReadLine();
                        }
                        else if ((sInStr[0] == '#') && (sInStr[1] == 'C') && (sInStr[2] == 'K'))// Checksum
                            sInStr = _fileToPrint.ReadLine();
                    }

                    if (!String.IsNullOrEmpty(sInStr) && sInStr.Contains(_CUT) && sGlbWinPrinterParams.bA4Paper && _bPaperIsA4 && _bIsTicket)
                    {
                        sTmp = String.Format("Printer_Windows : _CUT {0} {1}", sGlbWinPrinterParams.bA4Paper, _bPaperIsA4);
                        Logger.Info(sTmp);

                        switch (iA4_PrintStatus)
                        {
                            // prepara 2Q
                            case 0:
                                // verifica per rimanere nella pagina
                                if (_fLeftMargin < ev.PageSettings.PaperSize.Width / 2)
                                {
                                    _fLeftMargin = _fLeftMarginBk + ev.PageSettings.PaperSize.Width / 2;

                                    _fLogo_T_LeftMargin = _fLogo_T_LeftMarginBk + ev.PageSettings.PaperSize.Width / 2;
                                    _fLogo_B_LeftMargin = _fLogo_B_LeftMarginBk + ev.PageSettings.PaperSize.Width / 2;
                                }

                                _fCanvasVertPos_Q4 = _fCanvasVertPos; // VerticalPosition relativa alla fine stampa Q1

                                if (!_bPageContinueSameHorPos)
                                    _fCanvasVertPos = ev.PageSettings.Margins.Top;

                                for (i = -1; i < _iInitialRowsToAdd; i++) // N righe di inizio stampa
                                    PrintCanvas(pg, "");

                                iA4_PrintStatus = (iA4_PrintStatus + 1) % 4;
                                break;

                            // prepara 4Q, solo _fCanvasVertPos
                            case 1:
                                if (_fCanvasVertPos_Q4 > iPaperSizeHeight * PAGE_VERT_SIZE_PERC2)
                                {
                                    // reset generale ed avanzamento pagina successiva
                                    _fLeftMargin = _sWinPrinterParams.iTckLeftMargin * _mm_to_gu;
                                    _fCanvasVertPos = iPaperSizeHeight;

                                    _fLogo_T_LeftMargin = _fLogo_T_LeftMarginBk;
                                    _fLogo_B_LeftMargin = _fLogo_B_LeftMarginBk;

                                    iA4_PrintStatus = 0;

                                    _bPageContinueSameHorPos = false;
                                    ev.HasMorePages = true;
                                    break;
                                }
                                else if (_fCanvasVertPos_Q4 < iPaperSizeHeight * PAGE_VERT_SIZE_PERC1) // se TT finisce presto
                                {
                                    _fCanvasVertPos = iPaperSizeHeight * PAGE_VERT_SIZE_PERC1; // posiziona circa metà pagina
                                }
                                else if (_fCanvasVertPos < _fCanvasVertPos_Q4)
                                {
                                    _fCanvasVertPos = _fCanvasVertPos_Q4; // riprende VerticalPosition relativa alla fine stampa Q1
                                    PrintCanvas(pg, "");
                                }
                                else
                                    _fCanvasVertPos += _printFont.GetHeight(pg);

                                iA4_PrintStatus = (iA4_PrintStatus + 1) % 4;
                                PrintCanvas(pg, "");
                                break;

                            // prepara 4Q/1Q
                            case 2:
                            default:
                                // cambio pagina ed a capo
                                _fLeftMargin = _fLeftMarginBk;
                                _fCanvasVertPos = iPaperSizeHeight;

                                _fLogo_T_LeftMargin = _fLogo_T_LeftMarginBk;
                                _fLogo_B_LeftMargin = _fLogo_B_LeftMarginBk;

                                iA4_PrintStatus = 0;

                                _bPageContinueSameHorPos = false;
                                ev.HasMorePages = true;
                                break;
                        }

                        sInStr = _fileToPrint.ReadLine();
                        sInStr = _fileToPrint.ReadLine();

                        Console.WriteLine("Printer_Windows: iA4_PrintStatus = {0}", iA4_PrintStatus);
                    }
                    else if (!String.IsNullOrEmpty(sInStr) && sInStr.Contains(_CUT))
                    {
                        sInStr = _fileToPrint.ReadLine();
                        sInStr = _fileToPrint.ReadLine();

                        break;
                    }
                    // testo normale
                    else
                    {
                        PrintCanvas(pg, sInStr);
                        //Console.WriteLine("Printer_Windows: {0}", sInStr);
                    }
                }

                /*************************************
                 * 		Stampa del Logo Bottom
                 *************************************/
                if (_bLogoCheck_B && bLogoRequested_B)
                {
                    _fLogo_B_LeftMargin = _fLogoCenter + (ev.MarginBounds.Width / _fH_px_to_gu - _img_B.Size.Width * _fHZoom) * _fH_px_to_gu / 2.0f;

                    if (_fLogo_B_LeftMargin < 0)
                        _fLogo_B_LeftMargin = _fLogoCenter;

                    RectangleF imageRect = new RectangleF(_fLogo_B_LeftMargin, _fCanvasVertPos, _img_B.Size.Width * _fHZoom * _fH_px_to_gu,
                                                            _img_B.Size.Height * _fVZoom * _fV_px_to_gu);

                    pg.DrawImage(_img_B, imageRect);

                    _fCanvasVertPos += _img_B.Size.Height * _fVZoom * _fV_px_to_gu;

                    PrintCanvas(pg, "");

                    if (!_bLogoPrinted_B)
                    {
                        _bLogoPrinted_B = true;

                        sTmp = String.Format("Printer_Windows Logo: {0:0.00}, {1:0.00}, {2:0.00}, {3:0.00}", _fLogo_B_LeftMargin, _fCanvasVertPos,
                                                _img_B.Size.Width * _fHZoom * _fH_px_to_gu, _img_B.Size.Height * _fVZoom * _fV_px_to_gu);
                        Logger.Info(sTmp);
                    }
                }

                /******************************************************
                                   BAR CODE EAN13
                  effettua la stampa solo se il flag bStampaBarcode
                  è abilitato dal dialogo FrmImpostaTipoCassa
                 ******************************************************/

                // Create a new pen.
                Pen blackPen = new Pen(Brushes.Black, 2.0f);
                fBC_Zoom = 1.6f; // per rendere uguale strip nere e bianche

                float fBarcodeZoom = 1.2f;

                if (bBarcodeRequested)
                {
                    fBC_LeftMargin = _fLogoCenter + (ev.MarginBounds.Width / _fH_px_to_gu - 95 * blackPen.Width * fBC_Zoom * fBarcodeZoom) * _fH_px_to_gu / 2.0f;

                    if (fBC_LeftMargin < 0)
                        fBC_LeftMargin = 0;

                    fBC_Height = BARCODE_HEIGHT * _fV_px_to_gu;

                    sBarcode = String.Format("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}{11}",
                        _cCategoriaStampa[0], _cCategoriaStampa[1],                                             // 2 categoria di stampa
                        _sDataStr[0], _sDataStr[1], _sDataStr[2], _sDataStr[3], _sDataStr[4], _sDataStr[5],     // date
                        _sOrdineNum[0], _sOrdineNum[1], _sOrdineNum[2], _sOrdineNum[3]);                        // Scontrino num

                    if (_sFileToPrintParam.Contains(NOME_FILE_SAMPLE_TEXT))
                    {
                        Barcode_EAN13.BuildBarcodeID("010406220123");
                    }
                    else
                        Barcode_EAN13.BuildBarcodeID(sBarcode);

                    for (i = 0; i <= 94; i++)
                    {
                        if (Barcode_EAN13._sBuilString[i] == '1')
                            pg.DrawLine(blackPen, fBC_LeftMargin + i * blackPen.Width * fBarcodeZoom * _fH_px_to_gu * fBC_Zoom, _fCanvasVertPos,
                                fBC_LeftMargin + i * blackPen.Width * fBarcodeZoom * _fH_px_to_gu * fBC_Zoom, _fCanvasVertPos + fBC_Height);
                    }

                    _fCanvasVertPos += fBC_Height;

                    // _sBarcodeID comprende il checksum
                    sTmp = String.Format("{0} {1} {2} {3} {4} {5} {6} {7} {8} {9} {10} {11} {12}",
                            Barcode_EAN13._sBarcodeID[0], Barcode_EAN13._sBarcodeID[1], Barcode_EAN13._sBarcodeID[2], Barcode_EAN13._sBarcodeID[3],
                            Barcode_EAN13._sBarcodeID[4], Barcode_EAN13._sBarcodeID[5], Barcode_EAN13._sBarcodeID[6], Barcode_EAN13._sBarcodeID[7],
                            Barcode_EAN13._sBarcodeID[8], Barcode_EAN13._sBarcodeID[9], Barcode_EAN13._sBarcodeID[10], Barcode_EAN13._sBarcodeID[11],
                            Barcode_EAN13._sBarcodeID[12]);

                    Font BC_Font = new Font("Arial", 11.0f);
                    pg.DrawString(sTmp, BC_Font, Brushes.Black, fBC_LeftMargin + 8, _fCanvasVertPos, new StringFormat());

                    Logger.Info(String.Format("Printer_Windows : _sBarcodeID = {0}", sTmp));
                }

                // forza uscita
                if (ev.HasMorePages == true)
                    break;

            } // end while()


            if (!_bTicketNumFound)
            {
                _WrnMsg.iErrID = WRN_TNFF;
                _WrnMsg.sNomeFile = _sFileToPrintParam;
                WarningManager(_WrnMsg);
            }

            // nel caso di carta A4, A5 meglio evitare righe aggiuntive pre-taglio
            if (!(sGlbWinPrinterParams.bA4Paper || sGlbWinPrinterParams.bA5Paper) && (_finalRowsToAdd > 0))
            {
                for (i = 0; i < _finalRowsToAdd - 1; i++) // N righe di fine stampa
                    PrintCanvas(pg, " ");
            }

            PrintCanvas(pg, "_");

            // valuta se servono altre pagine, 25.4*32/100 = 8mm
            if (_fCanvasVertPos > (iPaperSizeHeight - 32))
            {
                Console.WriteLine("************************************");
                Console.WriteLine("** Printer_Windows: cambio pagina ***");
                Console.WriteLine("***********************************");

                sTmp = String.Format("Printer_Windows : cambio pagina 2 {0} {1}", _fCanvasVertPos, iPaperSizeHeight - 32);
                Logger.Info(sTmp);

                // proseguimento a pagina successiva senza andare a capo
                if (ev.HasMorePages == false)
                    _bPageContinueSameHorPos = true;

                ev.HasMorePages = true;
            }
            else
            {
                ev.HasMorePages = false;  // uscita loop
            }
        }

        static void PrintCanvas(Graphics pgParam, float fSize, float fVertSep, String sStrParam)
        {
            Font printFont = new Font(_sWinPrinterParams.sTckFontType, _sWinPrinterParams.fTckFontSize * fSize * (_sWinPrinterParams.iTckZoomValue / 100.0f));

            pgParam.DrawString(sStrParam, printFont, Brushes.Black, _fLeftMargin, _fCanvasVertPos);

            _fCanvasVertPos += printFont.GetHeight(pgParam) * fVertSep;
        }

        static void PrintCanvas(Graphics pgParam, String sStrParam)
        {
            pgParam.DrawString(sStrParam, _printFont, Brushes.Black, _fLeftMargin, _fCanvasVertPos);

            _fCanvasVertPos += _printFont.GetHeight(pgParam);
        }

        /***************************************
                 test di esempio di stampa
         ***************************************/
        public static void PrintSampleText(TWinPrinterParams sWinPrintParams)
        {
            String sTmp, sFileToPrint;

            sFileToPrint = BuildSampleText(PRINTER_TYPE.STAMPANTE_USB_ETH, sWinPrintParams);

            _sOrdineNum = "0123"; // per sampleText

            sTmp = String.Format("Printer_Windows : printWinSampleText() {0}", sFileToPrint);
            Logger.Info(sTmp);

            PrintFile(sFileToPrint, sWinPrintParams, NUM_SEP_PRINT_GROUPS); // OK
        }

    }
}
