/*******************************************************************************
	NomeFile : StandCommonSrc\Printer_GenericDlg.cs
    Data	 : 01.01.2027
	Autore   : Mauro Artuso/nicola02nb

	Descrizione : classe per la gestione della Form per l'impostazione dei
                  parametri generici delle stampanti
 *******************************************************************************/

using System;
using System.Windows.Forms;
using static StandCommonFiles.ComDef;
using static StandCommonFiles.CommonCl;

using static StandFacile.dBaseIntf;
using static StandFacile.glb;

namespace StandFacile
{
    /// <summary>
    /// classe per l'impostazione dei parametri generici di stampa
    /// </summary>
    public partial class GenPrinterDlg : Form
    {
#pragma warning disable IDE0044

        readonly ToolTip _tt = new ToolTip
        {
            InitialDelay = 50,
            ShowAlways = true
        };

        static bool _bListinoModificato;
        static int _iGenericPrintOptions_Copy;

        /// <summary>ottiene flag di modifica listino necessaria</summary>
        public static bool GetListinoModificato() { return _bListinoModificato; }

        /// <summary>riferimento a GenPrinterDlg</summary>
        public static GenPrinterDlg _rGenPrinterDlg;

        /// <summary>costruttore</summary>
        public GenPrinterDlg()
        {
            InitializeComponent();

            _rGenPrinterDlg = this;

            Logger.Info("GenPrinterDlg : Init in");

#if STANDFACILE

            // se cassa secondaria e DB si può scegliere
            if (DataManager.CheckIf_CassaSec_and_NDB())
            {
                Height = 352;
                GP_ckBoxLocalSettings.Visible = true;
                GP_ckBoxLocalSettings.Checked = (ReadRegistry(GEN_PRINT_LOC_STORE_KEY, 0) == 1);

                CheckBoxLocalSettings_CheckedChanged(this, null);
            }
            else
            {
                Height = 300;
                GP_ckBoxLocalSettings.Visible = false;
                GP_ckBoxLocalSettings.Checked = false;
            }

#else
            // se STAND_MONITOR || STAND_CUCINA si può scegliere
            Height = 352;
            GP_ckBoxLocalSettings.Visible = true;
            GP_ckBoxLocalSettings.Checked = (ReadRegistry(GEN_PRINT_LOC_STORE_KEY, 0) == 1);

            CheckBoxLocalSettings_CheckedChanged(this, null);
#endif

            Init(false);

            Logger.Info("GenPrinterDlg : Init out");

            return;
        }

        /// <summary>
        /// inizializza i controlli dal SF_Data (HeadOrdini) o dal registro
        /// </summary>
        public void Init(bool bShow)
        {
            int iGenericPrintOptions;


            if (GP_ckBoxLocalSettings.Checked)
            {
                iGenericPrintOptions = ReadRegistry(GEN_PRINT_OPT_KEY, 1);
            }
            else
            {
                // copia impostazioni di stampa
#if STANDFACILE
                iGenericPrintOptions = SF_Data.iGenericPrintOptions;
#else
                iGenericPrintOptions = DB_Data.iGenericPrintOptions;
#endif

            }

#if STANDFACILE
            _iGenericPrintOptions_Copy = SF_Data.iGenericPrintOptions;
#else
            _iGenericPrintOptions_Copy = DB_Data.iGenericPrintOptions;
#endif

            // caricato comunque dal Listino
            GP_checkBox_CopertiNelleCopie.Checked = IsBitSet(_iGenericPrintOptions_Copy, (int)GEN_PRINTER_OPTS.BIT_PLACESETTS_PRINT_ON_COPIES_REQUIRED);
            GP_checkBox_CassaInlineNumero.Checked = IsBitSet(_iGenericPrintOptions_Copy, (int)GEN_PRINTER_OPTS.BIT_CASSA_INLINE);
            GP_checkBox_ShowUnitPriceOnReceipt.Checked = IsBitSet(_iGenericPrintOptions_Copy, (int)GEN_PRINTER_OPTS.BIT_UNIT_PRICE_MODE_ON_RECEIPT);
            GP_checkBox_CenterTableAndName.Checked = IsBitSet(_iGenericPrintOptions_Copy, (int)GEN_PRINTER_OPTS.BIT_CENTER_TABLE_AND_NAME);
            GP_checkBox_StarsOnUnderGroup.Checked = IsBitSet(_iGenericPrintOptions_Copy, (int)GEN_PRINTER_OPTS.BIT_STARS_ON_UNDER_GROUP);

            // caricato dal DB o da impostazioni locali
            GP_checkBox_LogoNelleCopie.Checked = IsBitSet(iGenericPrintOptions, (int)GEN_PRINTER_OPTS.BIT_LOGO_PRINT_ON_COPIES_REQUIRED);

            GP_numUpDown_RigheIniziali.Value = GetNumberOfSetBits(iGenericPrintOptions, (int)GEN_PRINTER_OPTS.BIT_EMPTY_ROWS_INITIAL, 4);
            GP_numUpDown_RigheFinali.Value = GetNumberOfSetBits(iGenericPrintOptions, (int)GEN_PRINTER_OPTS.BIT_EMPTY_ROWS_FINAL, 4);

            if (bShow)
                ShowDialog();
        }

        /// <summary>
        /// funzione chiamata da STAND_CUCINA || STAND_MONITOR <br/>
        /// oppure da STAND_FACILE ma solo da CASSA_SECONDARIA
        /// </summary>
        private void CheckBoxLocalSettings_CheckedChanged(object sender, EventArgs e)
        {
            if (GP_ckBoxLocalSettings.Checked)
            {
#if STANDFACILE
                if (DataManager.CheckIf_CassaSec_and_NDB())
                {
                    GP_checkBox_CopertiNelleCopie.Enabled = false;
                    GP_checkBox_CassaInlineNumero.Enabled = false;
                    GP_checkBox_CenterTableAndName.Enabled = false;
                    GP_checkBox_StarsOnUnderGroup.Enabled = false;
                }
                else
#endif
                {
                    GP_checkBox_CopertiNelleCopie.Enabled = true;
                    GP_checkBox_CassaInlineNumero.Enabled = true;
                    GP_checkBox_CenterTableAndName.Enabled = true;
                    GP_checkBox_StarsOnUnderGroup.Enabled = true;
                }

                GP_checkBox_LogoNelleCopie.Enabled = true;

                GP_labelEmptyInitial.Enabled = true;
                GP_labelEmptyFinal.Enabled = true;
                GP_numUpDown_RigheIniziali.Enabled = true;
                GP_numUpDown_RigheFinali.Enabled = true;
            }
            else
            {
                GP_checkBox_CopertiNelleCopie.Enabled = false;
                GP_checkBox_LogoNelleCopie.Enabled = false;
                GP_checkBox_CassaInlineNumero.Enabled = false;
                GP_checkBox_CenterTableAndName.Enabled = false;
                GP_checkBox_StarsOnUnderGroup.Enabled = false;

                GP_labelEmptyInitial.Enabled = false;
                GP_labelEmptyFinal.Enabled = false;
                GP_numUpDown_RigheIniziali.Enabled = false;
                GP_numUpDown_RigheFinali.Enabled = false;
            }

            Init(false);
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            int iGenPrinterOptionsCopy;

            _bListinoModificato = false;

            iGenPrinterOptionsCopy = 0;

            iGenPrinterOptionsCopy = UpdateBit(iGenPrinterOptionsCopy, GP_checkBox_CopertiNelleCopie.Checked, (int)GEN_PRINTER_OPTS.BIT_PLACESETTS_PRINT_ON_COPIES_REQUIRED);
            iGenPrinterOptionsCopy = UpdateBit(iGenPrinterOptionsCopy, GP_checkBox_LogoNelleCopie.Checked, (int)GEN_PRINTER_OPTS.BIT_LOGO_PRINT_ON_COPIES_REQUIRED);

            iGenPrinterOptionsCopy = UpdateBit(iGenPrinterOptionsCopy, GP_checkBox_CassaInlineNumero.Checked, (int)GEN_PRINTER_OPTS.BIT_CASSA_INLINE);
            iGenPrinterOptionsCopy = UpdateBit(iGenPrinterOptionsCopy, GP_checkBox_ShowUnitPriceOnReceipt.Checked, (int)GEN_PRINTER_OPTS.BIT_UNIT_PRICE_MODE_ON_RECEIPT);
            iGenPrinterOptionsCopy = UpdateBit(iGenPrinterOptionsCopy, GP_checkBox_StarsOnUnderGroup.Checked, (int)GEN_PRINTER_OPTS.BIT_STARS_ON_UNDER_GROUP);
            iGenPrinterOptionsCopy = UpdateBit(iGenPrinterOptionsCopy, GP_checkBox_CenterTableAndName.Checked, (int)GEN_PRINTER_OPTS.BIT_CENTER_TABLE_AND_NAME);

            iGenPrinterOptionsCopy = SetNumberOfSetBits(iGenPrinterOptionsCopy, (int)GP_numUpDown_RigheIniziali.Value, (int)GEN_PRINTER_OPTS.BIT_EMPTY_ROWS_INITIAL, 4);
            iGenPrinterOptionsCopy = SetNumberOfSetBits(iGenPrinterOptionsCopy, (int)GP_numUpDown_RigheFinali.Value, (int)GEN_PRINTER_OPTS.BIT_EMPTY_ROWS_FINAL, 4);

            if (SF_Data.iGenericPrintOptions != iGenPrinterOptionsCopy)
            {
                _bListinoModificato = true;

                SF_Data.iGenericPrintOptions = iGenPrinterOptionsCopy;
            }

#if STANDFACILE
            AnteprimaDlg.rAnteprimaDlg.RedrawReceipt();
#endif

            WriteRegistry(GEN_PRINT_LOC_STORE_KEY, GP_ckBoxLocalSettings.Checked ? 1 : 0);

            if (GP_ckBoxLocalSettings.Checked)
                WriteRegistry(GEN_PRINT_OPT_KEY, iGenPrinterOptionsCopy);

            Hide();
            Logger.Info("GenPrinterDlg : OKBtnClick");
        }

        private void GenPrinterDlg_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            // evita la distruzione della form creando una eccezione alla successiva apertura
            e.Cancel = true;
        }

    }
}
