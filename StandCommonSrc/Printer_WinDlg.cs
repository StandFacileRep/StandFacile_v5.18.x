/*******************************************************************************
	NomeFile : StandCommonSrc/WinPrinterDlg.cs
    Data	 : 02.01.2027
	Autore   : Mauro Artuso

	Descrizione : classe per la gestione della Form per l'impostazione dei
                  parametri delle stampanti mediante Driver Windows
 *******************************************************************************/

using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Printing;

using StandCommonFiles;
using static StandCommonFiles.ComDef;
using static StandCommonFiles.CommonCl;

using static StandFacile.glb;
using static StandFacile.Config;

namespace StandFacile
{
    /// <summary>
    /// classe per l'impostazione della stampante windows  <br/>
    /// cioè gestita mediante driver
    /// </summary>
    public partial class WinPrinterDlg : Form
    {
#pragma warning disable IDE0044

        readonly ToolTip _tt = new ToolTip
        {
            InitialDelay = 50,
            ShowAlways = true
        };

        /// <summary>stringa per il salvataggio nel registro del tipo di font Scontrino con stampa windows</summary>
        const String TCK_WIN_FONT_TYPE_KEY = "sWinTckFontType";
        /// <summary>stringa per il salvataggio nel registro del font report con stampa windows</summary>
        const String REP_WIN_FONT_TYPE_KEY = "sWinRepFontType";

        /// <summary>stringa per il salvataggio nel registro della dimensione font Scontrino con stampa windows</summary>
        const String TCK_WIN_FONT_SIZE_KEY = "fWinTckFontSize";
        /// <summary>stringa per il salvataggio nel registro della dimensione font report con stampa windows</summary>
        const String REP_WIN_FONT_SIZE_KEY = "fWinRepFontSize";

        /// <summary>stringa per il salvataggio nel registro dello style font Scontrino con stampa windows</summary>
        const String TCK_WIN_FONT_STYLE_KEY = "iWinTckFontStyle";
        /// <summary>stringa per il salvataggio nel registro dello style font report con stampa windows</summary>
        const String REP_WIN_FONT_STYLE_KEY = "iWinRepFontStyle";

        /// <summary>stringa per il salvataggio nel registro del margine sx Scontrino con stampa windows</summary>
        const String TCK_WIN_FONT_MARGIN_KEY = "iWinTckLeftMargin";
        /// <summary>stringa per il salvataggio nel registro del margine sx report con stampa windows</summary>
        const String REP_WIN_FONT_MARGIN_KEY = "iWinRepLeftMargin";

        /// <summary>stringa per il salvataggio nel registro del nome del Logo Top con stampa windows</summary>
        const String WIN_LOGO_NAME_KEY_T = "sWinLogoName_T";
        /// <summary>stringa per il salvataggio nel registro del nome del Logo Bottom con stampa windows</summary>
        const String WIN_LOGO_NAME_KEY_B = "sWinLogoName_B";

        /// <summary>stringa per il salvataggio nel registro dello zoom  per il Scontrino con stampa windows</summary>
        const String TCK_WIN_ZOOM_KEY = "iWinTicketZoom";
        /// <summary>stringa per il salvataggio nel registro dello zoom  per i reports con stampa windows</summary>
        const String REP_WIN_ZOOM_KEY = "iWinReportsZoom";
        /// <summary>stringa per il salvataggio nel registro dello zoom  per il Logo con stampa windows</summary>
        const String LOGO_WIN_ZOOM_KEY = "iWinLogoZoom";
        /// <summary>stringa per il salvataggio nel registro del centro per il Logo con stampa windows</summary>
        const String LOGO_WIN_CENTER_KEY = "iWinLogoCenter";

        bool _bInitComplete = false;

        int _yDisp;

        static Font _tckFont, _repFont;
        FontDialog fontTckDlg, fontRepDlg;

        Image LogoImage_T, LogoImage_B;
        TWinPrinterParams _sWinPrinterParamsCopy;

        /// <summary>riferimento a WinPrinterDlg</summary>
        public static WinPrinterDlg _rWinPrinterDlg;

        // deve stare qui per non essere instanziato spesso
        static PrintDocument pd = new PrintDocument();

        static PrinterSettings settings = new PrinterSettings();
        static String sDefaultPrinter;

        /// <summary>ottiene l'immagine bitmap del Logo Top o Bottom</summary>
        public Image GetWinPrinterLogo(bool bLogoParam) { return bLogoParam ? LogoImage_T : LogoImage_B; }

        static TErrMsg _ErrMsg;

        /// <summary>costruttore</summary>
        public WinPrinterDlg()
        {
            InitializeComponent();

            _rWinPrinterDlg = this;

            fontTckDlg = new FontDialog()
            {
                FixedPitchOnly = true
            };

            fontRepDlg = new FontDialog()
            {
                FixedPitchOnly = true
            };

            _sWinPrinterParamsCopy = new TWinPrinterParams(0);

            Init(false); // imposta sGlbWinPrinterParams, VIP
        }

        /// <summary>
        /// Inizializzazione con lettura dal Registro
        /// </summary>
        public bool Init(bool bShow)
        {
            int i = 0;

            String sLogStr;
            DialogResult result = DialogResult.None;

            Logger.Info("WinPrinterDlg : Init in");

            // stampante Windows di Default
            sDefaultPrinter = settings.PrinterName;

            // inizializzazione flags stampanti ESC POS, punto unico
            iGlbEscPosPrinterType = ReadRegistry(WIN_ESC_POS_MODEL_KEY, 0);

            WP_checkBox_escpos.Checked = IsBitSet(iGlbEscPosPrinterType, NUM_SEP_PRINT_GROUPS);
            WP_checkBox_CashDrawer.Checked = IsBitSet(iGlbEscPosPrinterType, NUM_SEP_PRINT_GROUPS + 3);

            AggiornaAspettoControlli(true);

            //	letto anche dalla classe TFrmPrintConfig() così non ci sono problemi di ordine della
            //	instanziazione delle classi

            //  l'ultimo elemento del vettore è la stampante messaggi, poi di riepilogo, poi la Locale ( = non quella delle copie)
            sGlbWinPrinterParams.sRcpPrinterModel = ReadRegistry(WIN_PRINTER_MODEL_KEY, sDefaultPrinter);

            sGlbWinPrinterParams.iRcpPrinterModel = 0;

            PrintersListCombo.Items.Clear();

            PrintersListCombo.Items.Add(_LEGACY_PRINTER);

            // controllo per verificare che ci sia almeno una stampante presente
            if (PrinterSettings.InstalledPrinters.Count == 0)
                WarningManager(WRN_PRTNP);

            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                if (!bShow)
                {
                    sLogStr = String.Format("WinPrinterDlg : InstalledPrinters {0}", printer);
                    Logger.Info(sLogStr);
                }

                PrintersListCombo.Items.Add(printer);

                if (printer == sGlbWinPrinterParams.sRcpPrinterModel)
                {
                    sGlbWinPrinterParams.iRcpPrinterModel = i + 1;

                    sLogStr = String.Format("WinPrinterDlg : iRcpPrinterModel = {0}", sGlbWinPrinterParams.iRcpPrinterModel);
                    Logger.Info(sLogStr);
                }

                i++;
            }

            sLogStr = String.Format("WinPrinterDlg : prima di PrintersListCombo {0}, {1}", PrintersListCombo.Items.Count, sGlbWinPrinterParams.iRcpPrinterModel);
            Logger.Info(sLogStr);

            if (PrintersListCombo.Items.Count > 0)
            {
                // imposta nel combo la stampante Locale
                if ((sGlbWinPrinterParams.iRcpPrinterModel >= 0) && (sGlbWinPrinterParams.iRcpPrinterModel < PrintersListCombo.Items.Count))
                {
                    if (IsBitSet(iGlbEscPosPrinterType, NUM_SEP_PRINT_GROUPS))
                        PrintersListCombo.Text = sGlbWinPrinterParams.sRcpPrinterModel;
                    else
                        PrintersListCombo.SelectedIndex = sGlbWinPrinterParams.iRcpPrinterModel;
                }
                else
                    PrintersListCombo.SelectedIndex = 0;
            }

#if STANDFACILE
            // 7+1, sPrinterModel è sopra
            sGlbWinPrinterParams.sLogoName_T = ReadRegistry(WIN_LOGO_NAME_KEY_T, "");
            sGlbWinPrinterParams.sLogoName_B = ReadRegistry(WIN_LOGO_NAME_KEY_B, "");

            sGlbWinPrinterParams.bA4Paper = CheckService(CFG_COMMON_STRINGS.PRINT_ON_A4_PAPER);
            sGlbWinPrinterParams.bA5Paper = CheckService(CFG_COMMON_STRINGS.PRINT_ON_A5_PAPER);
#endif

            sGlbWinPrinterParams.sTckFontType = ReadRegistry(TCK_WIN_FONT_TYPE_KEY, "Lucida Console");
            sGlbWinPrinterParams.fTckFontSize = ReadRegistry(TCK_WIN_FONT_SIZE_KEY, 1100) / 100.0f;
            sGlbWinPrinterParams.sTckFontStyle = (FontStyle)ReadRegistry(TCK_WIN_FONT_STYLE_KEY, 0);
            sGlbWinPrinterParams.iTckLeftMargin = ReadRegistry(TCK_WIN_FONT_MARGIN_KEY, 10);

            //if (sGlbWinPrinterParams.fTckFontSize < 5)
            //    sGlbWinPrinterParams.fTckFontSize = 11;

            if (sGlbWinPrinterParams.iTckLeftMargin < numUpDown_RcpMargin.Minimum)
                sGlbWinPrinterParams.iTckLeftMargin = (int)numUpDown_RcpMargin.Minimum;

            if (sGlbWinPrinterParams.iTckLeftMargin > numUpDown_RcpMargin.Maximum)
                sGlbWinPrinterParams.iTckLeftMargin = (int)numUpDown_RcpMargin.Maximum;

            String stmp = sGlbWinPrinterParams.sTckFontType;

            _tckFont = new Font(sGlbWinPrinterParams.sTckFontType, sGlbWinPrinterParams.fTckFontSize, sGlbWinPrinterParams.sTckFontStyle);

            sGlbWinPrinterParams.sRepFontType = ReadRegistry(REP_WIN_FONT_TYPE_KEY, "Lucida Console");
            sGlbWinPrinterParams.fRepFontSize = ReadRegistry(REP_WIN_FONT_SIZE_KEY, 900) / 100.0f;
            sGlbWinPrinterParams.sRepFontStyle = (FontStyle)ReadRegistry(REP_WIN_FONT_STYLE_KEY, 0);
            sGlbWinPrinterParams.iRepLeftMargin = ReadRegistry(REP_WIN_FONT_MARGIN_KEY, 10);

            //if (sGlbWinPrinterParams.fRepFontSize < 5)
            //    sGlbWinPrinterParams.fRepFontSize = 9;

            if (sGlbWinPrinterParams.iRepLeftMargin < numUpDown_RepMargin.Minimum)
                sGlbWinPrinterParams.iRepLeftMargin = (int)numUpDown_RepMargin.Minimum;

            if (sGlbWinPrinterParams.iRepLeftMargin > numUpDown_RepMargin.Maximum)
                sGlbWinPrinterParams.iRepLeftMargin = (int)numUpDown_RepMargin.Maximum;

            _repFont = new Font(sGlbWinPrinterParams.sRepFontType, sGlbWinPrinterParams.fRepFontSize, sGlbWinPrinterParams.sRepFontStyle);

            sGlbWinPrinterParams.iTckZoomValue = ReadRegistry(TCK_WIN_ZOOM_KEY, 100);
            sGlbWinPrinterParams.iRepZoomValue = ReadRegistry(REP_WIN_ZOOM_KEY, 100);
            sGlbWinPrinterParams.iLogoZoomValue = ReadRegistry(LOGO_WIN_ZOOM_KEY, 100);

            sGlbWinPrinterParams.iLogoCenter = ReadRegistry(LOGO_WIN_CENTER_KEY, 0);

            if (sGlbWinPrinterParams.iTckZoomValue < numUpDownRcpZoom.Minimum)
                sGlbWinPrinterParams.iTckZoomValue = 100;

            if (sGlbWinPrinterParams.iTckZoomValue > numUpDownRcpZoom.Maximum)
                sGlbWinPrinterParams.iTckZoomValue = 100;

            if (sGlbWinPrinterParams.iRepZoomValue < numUpDownRepZoom.Minimum)
                sGlbWinPrinterParams.iRepZoomValue = 100;

            if (sGlbWinPrinterParams.iRepZoomValue > numUpDownRepZoom.Maximum)
                sGlbWinPrinterParams.iRepZoomValue = 100;

            if (sGlbWinPrinterParams.iLogoZoomValue < numUpDownLogoZoom.Minimum)
                sGlbWinPrinterParams.iLogoZoomValue = 100;

            if (sGlbWinPrinterParams.iLogoZoomValue > numUpDownLogoZoom.Maximum)
                sGlbWinPrinterParams.iLogoZoomValue = 100;

            if (sGlbWinPrinterParams.iLogoCenter < numUpDown_LogoCenter.Minimum)
                sGlbWinPrinterParams.iLogoCenter = (int)numUpDown_LogoCenter.Minimum;

            if (sGlbWinPrinterParams.iLogoCenter > numUpDown_LogoCenter.Maximum)
                sGlbWinPrinterParams.iLogoCenter = (int)numUpDown_LogoCenter.Maximum;

            numUpDownRcpZoom.Value = sGlbWinPrinterParams.iTckZoomValue;
            numUpDownLogoZoom.Value = sGlbWinPrinterParams.iLogoZoomValue;
            numUpDownRepZoom.Value = sGlbWinPrinterParams.iRepZoomValue;

            //deve essere fdLimitSize per produrre effetto set

            //LogoImage.Width = LOGO_WIDTH / 2;
            //LogoImage.Height = LOGO_HEIGHT / 2;

#if !STANDFACILE

            WP_labelMarginRep.Visible = false;
            WP_labelZoomRep.Visible = false;
            WP_btnRepFontSelect.Enabled = false;
            WP_btnRepFontSelect.Visible = false;
            numUpDownRepZoom.Enabled = false;
            numUpDownRepZoom.Visible = false;
            numUpDown_RepMargin.Enabled = false;
            numUpDown_RepMargin.Visible = false;

            WP_logoImage.Enabled = false;
            WP_logoImage.Visible = false;
            WP_groupBoxLogoChoice.Enabled = false;
            WP_groupBoxLogoChoice.Visible = false;

            WP_lblLogoPreview.Enabled = false;
            WP_lblLogoPreview.Visible = false;
            WP_btnLogoFileSelect.Enabled = false;
            WP_btnLogoFileSelect.Visible = false;
            WP_btnDeleteLogo.Enabled = false;
            WP_btnDeleteLogo.Visible = false;

            WP_labelCenterLogo.Visible = false;
            numUpDown_LogoCenter.Visible = false;
            numUpDown_LogoCenter.Enabled = false;

            WP_labelZoomLogo.Visible = false;
            numUpDownLogoZoom.Visible = false;
            numUpDownLogoZoom.Enabled = false;


            WP_labelDefault.Visible = false;
            WP_btnDefaults.Visible = false;
            WP_btnDefaults.Enabled = false;


            // esegue solo una volta
            if (_yDisp == 0)
            {
                _yDisp = WP_btnSampleText.Top - WP_labelMarginRep.Top;

                Height -= _yDisp;

                WP_btnSampleText.Top = WP_btnDefaults.Top - 4;
                WP_labelCenterLogo.Top = WP_labelMarginRep.Top;
                WP_labelZoomLogo.Top = WP_labelZoomRep.Top;
                numUpDownLogoZoom.Top = numUpDownRepZoom.Top;
                numUpDown_LogoCenter.Top = numUpDown_RepMargin.Top;
            }
#endif
            // deve stare prima di RadioBtnLogo_Click
            _sWinPrinterParamsCopy = DeepCopy(sGlbWinPrinterParams);

            RadioBtnLogo_Click(this, null);

            sGlbWinPrinterParams.iLogoWidth_T = _sWinPrinterParamsCopy.iLogoWidth_T;
            sGlbWinPrinterParams.iLogoHeight_T = _sWinPrinterParamsCopy.iLogoHeight_T;

            sGlbWinPrinterParams.iLogoWidth_B = _sWinPrinterParamsCopy.iLogoWidth_B;
            sGlbWinPrinterParams.iLogoHeight_B = _sWinPrinterParamsCopy.iLogoHeight_B;

            _bInitComplete = true;

            // non chiamare qui UpdateWinPrinterParam()
            AggiornaAspettoControlli();

            if (bShow)
                result = ShowDialog();

            Logger.Info("WinPrinterDlg : Init out");

            return (result == DialogResult.OK); // true se è cliccato OK
        }

        /// <summary>
        ///  funzione che imposta tutti i parametri necessari a WinPrinterDlg<br/>
        ///  prelevandoli dai controlli e non dal Registro
        /// </summary>       
        void UpdateWinPrinterParam()
        {
            String sPrinterName;

            // 7, no Logo letto a parte
            sPrinterName = PrintersListCombo.Text;

            _sWinPrinterParamsCopy.sRcpPrinterModel = sPrinterName;
            _sWinPrinterParamsCopy.iRcpPrinterModel = PrintersListCombo.SelectedIndex;

            _sWinPrinterParamsCopy.iTckLeftMargin = (int)numUpDown_RcpMargin.Value;
            _sWinPrinterParamsCopy.iRepLeftMargin = (int)numUpDown_RepMargin.Value;
            _sWinPrinterParamsCopy.iLogoCenter = (int)numUpDown_LogoCenter.Value;

            _sWinPrinterParamsCopy.iTckZoomValue = (int)numUpDownRcpZoom.Value;
            _sWinPrinterParamsCopy.iRepZoomValue = (int)numUpDownRepZoom.Value;
            _sWinPrinterParamsCopy.iLogoZoomValue = (int)numUpDownLogoZoom.Value;

            // questi non sono controlli !
            // _sWinPrinterParamsCopy.iLogoWidth_T = sGlbWinPrinterParams.iLogoWidth_T;
            // _sWinPrinterParamsCopy.iLogoHeight_T = sGlbWinPrinterParams.iLogoHeight_T;

            // _sWinPrinterParamsCopy.iLogoWidth_B = sGlbWinPrinterParams.iLogoWidth_B;
            // _sWinPrinterParamsCopy.iLogoHeight_B = sGlbWinPrinterParams.iLogoHeight_B;
        }

        private void SampleTextBtn_Click(object sender, EventArgs e)
        {
            UpdateWinPrinterParam();
            AggiornaAspettoControlli();

            Logger.Info("WinPrinterDlg : SampleTextBtnClick");

            if (_sWinPrinterParamsCopy.sRcpPrinterModel == _LEGACY_PRINTER)
                Printer_Legacy.PrintSampleText(sGlbLegacyPrinterParams);
            else if (WP_checkBox_escpos.Checked)
                Printer_ESCPOS.PrintSampleText(_sWinPrinterParamsCopy);
            else
                Printer_Windows.PrintSampleText(_sWinPrinterParamsCopy);

        }

        /******************************************************************
            come regola qui i controlli non vengono	letti dal Registry
         ******************************************************************/
        void AggiornaAspettoControlli(bool bSilentModeParam = false)
        {
            int iParam1 = 0, iParam2 = 0;
            float fParam1;
            String sText;

            pd.PrinterSettings.PrinterName = _sWinPrinterParamsCopy.sRcpPrinterModel;

            // se è una stampante ESC POS
            if ((WP_checkBox_escpos.Checked) || (_sWinPrinterParamsCopy.sRcpPrinterModel == _LEGACY_PRINTER))
            {
                iParam1 = Printer_ESCPOS._printerWidth;
                iParam2 = (int)(297 * 203 / 25.4f);
            }
            else
            // se è una stampante windows
            {
                if (pd.PrinterSettings.IsValid)
                {

                    Logger.Info("WinPrinterDlg : sRcpPrinterModel = {0}", _sWinPrinterParamsCopy.sRcpPrinterModel);

                    //try {
                    //    Logger.Info("WinPrinterDlg : PaperSize.Width = {0}", pd.PrinterSettings.DefaultPageSettings.PaperSize.Width);
                    //}
                    //catch (Exception e) {
                    //    Logger.Info("WinPrinterDlg : errore PaperSize.Width,{0}", e.Message);
                    //}

                    //try {
                    //    Logger.Info("WinPrinterDlg : PaperSize.Height = {0}", pd.PrinterSettings.DefaultPageSettings.PaperSize.Height);
                    //}
                    //catch (Exception e) {
                    //    Logger.Info("WinPrinterDlg : errore PaperSize.Height,{0}", e.Message);
                    //}

                    //try {
                    //    Logger.Info("WinPrinterDlg : PrinterResolution.X = {0}", pd.PrinterSettings.DefaultPageSettings.PrinterResolution.X);
                    //}
                    //catch (Exception e) {
                    //    Logger.Info("WinPrinterDlg : errore PrinterResolution.X,{0}", e.Message);
                    //}

                    //try {
                    //    Logger.Info("WinPrinterDlg : PrinterResolution.Y = {0}", pd.PrinterSettings.DefaultPageSettings.PrinterResolution.Y);
                    //}
                    //catch (Exception e) {
                    //    Logger.Info("WinPrinterDlg : errore PrinterResolution.Y,{0}", e.Message);
                    //}

                    try
                    {
                        // istruzioni lente, quindi vanno entrambi prima del Clear()
                        iParam1 = pd.PrinterSettings.DefaultPageSettings.PaperSize.Width * pd.PrinterSettings.DefaultPageSettings.PrinterResolution.X / 100;
                        iParam2 = pd.PrinterSettings.DefaultPageSettings.PaperSize.Height * pd.PrinterSettings.DefaultPageSettings.PrinterResolution.Y / 100;
                    }
                    catch (Exception e)
                    {
                        _ErrMsg.sMsg = pd.PrinterSettings.PrinterName + " - " + e.Message;
                        _ErrMsg.iErrID = WRN_PNV;
                        WarningManager(_ErrMsg);
                    }
                }
                else
                {
                    _ErrMsg.sMsg = pd.PrinterSettings.PrinterName;

                    if (!bSilentModeParam)
                    {
                        _ErrMsg.iErrID = WRN_PNV;
                        WarningManager(_ErrMsg);
                    }
                }
            }

            if ((_tckFont != null) && (_repFont != null))
            {
                if ((_tckFont.Name != _sWinPrinterParamsCopy.sTckFontType) || (_tckFont.Size != _sWinPrinterParamsCopy.fTckFontSize) || (_tckFont.Style != _sWinPrinterParamsCopy.sTckFontStyle))
                {
                    _tckFont.Dispose();
                    _tckFont = new Font(_sWinPrinterParamsCopy.sTckFontType, _sWinPrinterParamsCopy.fTckFontSize, _sWinPrinterParamsCopy.sTckFontStyle);
                }

                if ((_repFont.Name != _sWinPrinterParamsCopy.sRepFontType) || (_repFont.Size != _sWinPrinterParamsCopy.fRepFontSize) || (_repFont.Style != _sWinPrinterParamsCopy.sRepFontStyle))
                {
                    _repFont.Dispose();
                    _repFont = new Font(_sWinPrinterParamsCopy.sRepFontType, _sWinPrinterParamsCopy.fRepFontSize, _sWinPrinterParamsCopy.sRepFontStyle);
                }
            }

            Memo.Clear();

            sText = "Stampante : " + _sWinPrinterParamsCopy.sRcpPrinterModel;
            Memo.AppendText(sText); Memo.AppendText(Environment.NewLine);

            sText = String.Format("Larghezza pagina : {0} px\n", iParam1);
            Memo.AppendText(sText); Memo.AppendText(Environment.NewLine);

            sText = String.Format("Lunghezza pagina : {0} px\n", iParam2);
            Memo.AppendText(sText); Memo.AppendText(Environment.NewLine);

            Memo.AppendText(Environment.NewLine);
            Memo.AppendText("Scontrini :"); Memo.AppendText(Environment.NewLine);

            sText = _sWinPrinterParamsCopy.sTckFontType;
            sText = "Tipo di Font : " + sText;
            Memo.AppendText(sText); Memo.AppendText(Environment.NewLine);

            fParam1 = _sWinPrinterParamsCopy.fTckFontSize;
            sText = String.Format("Dimensione Font : {0:0.00}\n", fParam1);
            Memo.AppendText(sText); Memo.AppendText(Environment.NewLine);

            Memo.AppendText(Environment.NewLine);
            Memo.AppendText("Riepiloghi :"); Memo.AppendText(Environment.NewLine);

            sText = _sWinPrinterParamsCopy.sRepFontType;
            sText = "Tipo di Font : " + sText;
            Memo.AppendText(sText); Memo.AppendText(Environment.NewLine);

            fParam1 = _sWinPrinterParamsCopy.fRepFontSize;
            sText = String.Format("Dimensione Font : {0:0.00}\n", fParam1);
            Memo.AppendText(sText); Memo.AppendText(Environment.NewLine);

            //Margini
            numUpDown_RcpMargin.Value = _sWinPrinterParamsCopy.iTckLeftMargin;
            numUpDown_RepMargin.Value = _sWinPrinterParamsCopy.iRepLeftMargin;
            numUpDown_LogoCenter.Value = _sWinPrinterParamsCopy.iLogoCenter;

            if ((WP_logoImage.Size.Height > 50) && !String.IsNullOrEmpty(_sWinPrinterParamsCopy.sLogoName_T) && WP_RadioBtnLogo_T.Checked)
            {
                String sTmp;
                sTmp = String.Format("Anteprima Logo_T {0} x {1} px :\n", _sWinPrinterParamsCopy.iLogoWidth_T, _sWinPrinterParamsCopy.iLogoHeight_T);
                WP_lblLogoPreview.Text = sTmp;
            }
            else if ((WP_logoImage.Size.Height > 50) && !String.IsNullOrEmpty(_sWinPrinterParamsCopy.sLogoName_B))
            {
                String sTmp;
                sTmp = String.Format("Anteprima Logo_B {0} x {1} px :\n", _sWinPrinterParamsCopy.iLogoWidth_B, _sWinPrinterParamsCopy.iLogoHeight_B);
                WP_lblLogoPreview.Text = sTmp;
            }
            else
                WP_lblLogoPreview.Text = "Anteprima Logo :";

            // abilita/disabilita alcuni controlli se è selezionata la stampante ESC POS
            numUpDown_RcpMargin.Enabled = !WP_checkBox_escpos.Checked;
            numUpDown_RepMargin.Enabled = !WP_checkBox_escpos.Checked;
            WP_labelMarginRcp.Enabled = !WP_checkBox_escpos.Checked;
            WP_labelMarginRep.Enabled = !WP_checkBox_escpos.Checked;

            WP_labelCenterLogo.Enabled = !WP_checkBox_escpos.Checked;
            numUpDown_LogoCenter.Enabled = !WP_checkBox_escpos.Checked;

            WP_btnRcpFontSelect.Enabled = !WP_checkBox_escpos.Checked;
            WP_labelZoomRcp.Enabled = !WP_checkBox_escpos.Checked;
            numUpDownRcpZoom.Enabled = !WP_checkBox_escpos.Checked;

            WP_btnRepFontSelect.Enabled = !WP_checkBox_escpos.Checked;
            WP_labelZoomRep.Enabled = !WP_checkBox_escpos.Checked;
            numUpDownRepZoom.Enabled = !WP_checkBox_escpos.Checked;

            WP_lblRecap.Enabled = !WP_checkBox_escpos.Checked;
            Memo.Enabled = !WP_checkBox_escpos.Checked;

            WP_checkBox_CashDrawer.Enabled = WP_checkBox_escpos.Checked;

            if (WP_checkBox_escpos.Checked)
                PrintersListCombo.DropDownStyle = ComboBoxStyle.DropDown; // editabile
            else
                PrintersListCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void BtnTicketsFontSelect_Click(object sender, EventArgs e)
        {
            fontTckDlg.Font = _tckFont;

            DialogResult result = fontTckDlg.ShowDialog();

            // See if OK was pressed.
            if (result == DialogResult.OK)
            {
                _sWinPrinterParamsCopy.sTckFontType = fontTckDlg.Font.Name;
                _sWinPrinterParamsCopy.fTckFontSize = fontTckDlg.Font.Size;
                _sWinPrinterParamsCopy.sTckFontStyle = fontTckDlg.Font.Style;

                UpdateWinPrinterParam();
                AggiornaAspettoControlli();
            }
        }

        private void BtnReportsFontSelect_Click(object sender, EventArgs e)
        {
            fontRepDlg.Font = _repFont;

            DialogResult result = fontRepDlg.ShowDialog();

            // See if OK was pressed.
            if (result == DialogResult.OK)
            {
                _sWinPrinterParamsCopy.sRepFontType = fontRepDlg.Font.Name;
                _sWinPrinterParamsCopy.fRepFontSize = fontRepDlg.Font.Size;
                _sWinPrinterParamsCopy.sRepFontStyle = fontRepDlg.Font.Style;

                UpdateWinPrinterParam();
                AggiornaAspettoControlli();
            }
        }

        private void PrintersListCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            String sPrinterName;

            if (!_bInitComplete) return;

            //legge dal combo ed aggiorna
            UpdateWinPrinterParam();
            AggiornaAspettoControlli();

            sPrinterName = PrintersListCombo.Text;
            Logger.Info("WinPrinterDlg : ComboChange" + sPrinterName);

        }

        void LogoDelete()
        {
            String sDir = "";

#if STANDFACILE
            sDir = DataManager.GetExeDir() + "\\";
#endif

            if (WP_RadioBtnLogo_T.Checked)
            {
                if (File.Exists(sDir + "Logo_T.jpg"))
                    File.Delete(sDir + "Logo_T.jpg");

                if (File.Exists(sDir + "Logo_T.bmp"))
                    File.Delete(sDir + "Logo_T.bmp");

                if (File.Exists(sDir + "Logo_T.png"))
                    File.Delete(sDir + "Logo_T.png");
            }
            else
            {
                if (File.Exists(sDir + "Logo_B.jpg"))
                    File.Delete(sDir + "Logo_B.jpg");

                if (File.Exists(sDir + "Logo_B.bmp"))
                    File.Delete(sDir + "Logo_B.bmp");

                if (File.Exists(sDir + "Logo_B.png"))
                    File.Delete(sDir + "Logo_B.png");
            }
        }

        private void BtnLogoFileSelect_Click(object sender, EventArgs e)
        {
            String sDir = "", sTmpDot;
            String sSourceFile, sDestinationFile;
            Bitmap tmpImage;

            OpenFileDialog FileOpenLogo = new OpenFileDialog()
            {
                Filter = "jpg files (*.jpg) |*.jpg|bmp files (*.bmp) |*.bmp|png files (*.png) |*.png| All files (*.*)|*.*"
            };

            DialogResult result = FileOpenLogo.ShowDialog();

            // See if OK was pressed.
            if (result == DialogResult.OK)
            {
                sSourceFile = FileOpenLogo.FileName;
                sTmpDot = Path.GetExtension(sSourceFile);

#if STANDFACILE
                sDir = DataManager.GetExeDir() + "\\";
#endif
                if (WP_RadioBtnLogo_T.Checked)
                    sDestinationFile = "Logo_T" + sTmpDot;
                else
                    sDestinationFile = "Logo_B" + sTmpDot;

                // copia del file
                if (sDestinationFile != sSourceFile)
                {
                    try
                    {
                        if (WP_logoImage.Image != null)
                        {
                            WP_logoImage.Image.Dispose();
                            WP_logoImage.Image = null;
                        }

                        GC.Collect();
                        GC.WaitForPendingFinalizers();

                        LogoDelete();

                        File.Copy(sSourceFile, sDir + sDestinationFile, true);

                        tmpImage = new Bitmap(sDir + sDestinationFile);

                        // controlli sul Logo
                        if ((tmpImage.Width > 50) && (tmpImage.Width < (LOGO_WIDTH + 100)) &&
                            (tmpImage.Height > 50) && (tmpImage.Height < (LOGO_HEIGHT + 100)))
                        {
                            WP_logoImage.Image = new Bitmap(tmpImage);

                            if (WP_RadioBtnLogo_T.Checked)
                            {
                                _sWinPrinterParamsCopy.sLogoName_T = sDestinationFile;
                                _sWinPrinterParamsCopy.iLogoWidth_T = tmpImage.Width;
                                _sWinPrinterParamsCopy.iLogoHeight_T = tmpImage.Height;

                                LogoImage_T = new Bitmap(tmpImage);
                            }
                            else
                            {
                                _sWinPrinterParamsCopy.sLogoName_B = sDestinationFile;
                                _sWinPrinterParamsCopy.iLogoWidth_B = tmpImage.Width;
                                _sWinPrinterParamsCopy.iLogoHeight_B = tmpImage.Height;

                                LogoImage_B = new Bitmap(tmpImage);
                            }
                        }
                        else
                            WarningManager(WRN_DLE);

                        // libera la risorsa file
                        tmpImage.Dispose();

                        AggiornaAspettoControlli();

                        Logger.Info("WinPrinterDlg : Load Logo" + sDestinationFile);
                    }
                    catch (Exception)
                    {
                        BtnDeleteLogo_Click(this, null); //elimina caricamenti successivi
                        Logger.Info("WinPrinterDlg : Exception nessun Logo Open");
                    }
                }
                else
                    Logger.Info("WinPrinterDlg : nessun Logo Open");
            }
        }

        private void NumUpDown_Click(object sender, EventArgs e)
        {
            UpdateWinPrinterParam();
        }

        private void BtnDeleteLogo_Click(object sender, EventArgs e)
        {
            if (WP_RadioBtnLogo_T.Checked)
                _sWinPrinterParamsCopy.sLogoName_T = "";
            else
                _sWinPrinterParamsCopy.sLogoName_B = "";

            if (WP_logoImage.Image != null)
            {
                WP_logoImage.Image.Dispose();
                WP_logoImage.Image = null;
            }

            AggiornaAspettoControlli();

            LogoDelete();

            Logger.Info("WinPrinterDlg : LogoDelete");
        }

        private void BtnDefaults_Click(object sender, EventArgs e)
        {
            numUpDown_RcpMargin.Value = 10;
            numUpDown_RepMargin.Value = 10;
            numUpDown_LogoCenter.Value = 0;

            numUpDownRcpZoom.Value = 100;
            numUpDownRepZoom.Value = 100;
            numUpDownLogoZoom.Value = 100;
        }

        /// <summary>
        /// funzione che carica l'immagine del Logo Top o Bottom, inizializzando le dimensioni<br/>
        /// e visualizzandola se il RadioButton corrispondente è selezionato
        /// </summary>
        private void RadioBtnLogo_Click(object sender, EventArgs e)
        {
            String sDir = "";
            Bitmap tmpImage;

#if STANDFACILE
            sDir = DataManager.GetExeDir() + "\\";
#endif

            if (File.Exists(sDir + _sWinPrinterParamsCopy.sLogoName_T))
            {
                tmpImage = new Bitmap(sDir + _sWinPrinterParamsCopy.sLogoName_T);
                LogoImage_T = new Bitmap(tmpImage);

                if (WP_RadioBtnLogo_T.Checked)
                    WP_logoImage.Image = new Bitmap(tmpImage);

                _sWinPrinterParamsCopy.iLogoWidth_T = tmpImage.Size.Width;
                _sWinPrinterParamsCopy.iLogoHeight_T = tmpImage.Size.Height;

                Logger.Info("WinPrinterDlg : Load Logo_T {0}", _sWinPrinterParamsCopy.sLogoName_T);

                // libera la risorsa file
                tmpImage.Dispose();
            }
            else if ((WP_logoImage.Image != null) && WP_RadioBtnLogo_T.Checked)
            {
                WP_logoImage.Image.Dispose();
                WP_logoImage.Image = null;

                Logger.Info("WinPrinterDlg : Init nessun Logo_T");
            }


            if (File.Exists(sDir + _sWinPrinterParamsCopy.sLogoName_B))
            {
                tmpImage = new Bitmap(sDir + _sWinPrinterParamsCopy.sLogoName_B);
                LogoImage_B = new Bitmap(tmpImage);

                if (WP_RadioBtnLogo_B.Checked)
                    WP_logoImage.Image = new Bitmap(tmpImage);

                _sWinPrinterParamsCopy.iLogoWidth_B = tmpImage.Size.Width;
                _sWinPrinterParamsCopy.iLogoHeight_B = tmpImage.Size.Height;

                Logger.Info("WinPrinterDlg : Load Logo_B {0}", _sWinPrinterParamsCopy.sLogoName_B);

                // libera la risorsa file
                tmpImage.Dispose();
            }
            else if ((WP_logoImage.Image != null) && WP_RadioBtnLogo_B.Checked)
            {
                WP_logoImage.Image.Dispose();
                WP_logoImage.Image = null;

                Logger.Info("WinPrinterDlg : Init nessun Logo_B");
            }

            AggiornaAspettoControlli();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            AggiornaAspettoControlli();
        }

        private void checkBox_escpos_Click(object sender, EventArgs e)
        {
            AggiornaAspettoControlli();
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            UpdateWinPrinterParam();
            AggiornaAspettoControlli();

            // acquisizione impostazioni
            sGlbWinPrinterParams = DeepCopy(_sWinPrinterParamsCopy);

#if STANDFACILE
            AnteprimaDlg.rAnteprimaDlg.RedrawReceipt();
#endif

            // 8 scrittura nel registro
            WriteRegistry(WIN_PRINTER_MODEL_KEY, sGlbWinPrinterParams.sRcpPrinterModel);

            WriteRegistry(WIN_LOGO_NAME_KEY_T, sGlbWinPrinterParams.sLogoName_T);
            WriteRegistry(WIN_LOGO_NAME_KEY_B, sGlbWinPrinterParams.sLogoName_B);

            WriteRegistry(TCK_WIN_FONT_TYPE_KEY, sGlbWinPrinterParams.sTckFontType);
            WriteRegistry(TCK_WIN_FONT_SIZE_KEY, sGlbWinPrinterParams.fTckFontSize * 100.0f);
            WriteRegistry(TCK_WIN_FONT_STYLE_KEY, (int)sGlbWinPrinterParams.sTckFontStyle);
            WriteRegistry(TCK_WIN_FONT_MARGIN_KEY, sGlbWinPrinterParams.iTckLeftMargin);

            WriteRegistry(REP_WIN_FONT_TYPE_KEY, sGlbWinPrinterParams.sRepFontType);
            WriteRegistry(REP_WIN_FONT_SIZE_KEY, sGlbWinPrinterParams.fRepFontSize * 100.0f);
            WriteRegistry(REP_WIN_FONT_STYLE_KEY, (int)sGlbWinPrinterParams.sRepFontStyle);
            WriteRegistry(REP_WIN_FONT_MARGIN_KEY, sGlbWinPrinterParams.iRepLeftMargin);

            WriteRegistry(TCK_WIN_ZOOM_KEY, sGlbWinPrinterParams.iTckZoomValue);
            WriteRegistry(REP_WIN_ZOOM_KEY, sGlbWinPrinterParams.iRepZoomValue);
            WriteRegistry(LOGO_WIN_ZOOM_KEY, sGlbWinPrinterParams.iLogoZoomValue);

            WriteRegistry(LOGO_WIN_CENTER_KEY, sGlbWinPrinterParams.iLogoCenter);

            iGlbEscPosPrinterType = UpdateBit(iGlbEscPosPrinterType, WP_checkBox_escpos.Checked, NUM_SEP_PRINT_GROUPS);
            iGlbEscPosPrinterType = UpdateBit(iGlbEscPosPrinterType, WP_checkBox_CashDrawer.Checked, NUM_SEP_PRINT_GROUPS + 3);
            WriteRegistry(WIN_ESC_POS_MODEL_KEY, iGlbEscPosPrinterType);

            Logger.Info("WinPrinterDlg : OKBtnClick");
        }

        private void WinPrinterDlg_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            // evita la distruzione della form creando una eccezione alla successiva apertura
            e.Cancel = true;
        }

    }
}
