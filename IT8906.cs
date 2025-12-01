using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ivi.Visa;
using NationalInstruments.Visa; // Optional, if using NI specific extensions
using System.Windows.Forms;

namespace STPL_ATS
{
    internal class IT8906
    {
        private MessageBasedSession mbSession;
        public bool OpenSession()
        {
            using (var rmSession = new ResourceManager())
            {
                try
                {
                    mbSession = (MessageBasedSession)rmSession.Open("USB0::0x2EC7::0x6900::800776011807510013::INSTR");
                    return true;
                }
                catch (InvalidCastException)
                {
                    MessageBox.Show("Resource selected must be a message-based session");
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
                return false;
            }
        }

        public void CloseSession()
            {
                mbSession.Dispose();
            }

            public string query(string qr_str)//"*IDN?"
        {
                try
                {
                    string textToWrite = ReplaceCommonEscapeSequences(qr_str);
                    mbSession.RawIO.Write(textToWrite);
                    return InsertCommonEscapeSequences(mbSession.RawIO.ReadString());
                }
                catch (Exception exp)
                {
                MessageBox.Show(exp.Message);
                }
                return null;
            }

            public void write(string msg)
            {
                try
                {
                    string textToWrite = ReplaceCommonEscapeSequences(msg);
                    mbSession.RawIO.Write(textToWrite);
                }
                catch (Exception exp)
                {
                MessageBox.Show(exp.Message);
                }
            }
            /*
            private void read_Click(object sender, System.EventArgs e)
            {
                readTextBox.Text = String.Empty;
                Cursor.Current = Cursors.WaitCursor;
                try
                {
                    readTextBox.Text = InsertCommonEscapeSequences(mbSession.RawIO.ReadString());
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }

            private void clear_Click(object sender, System.EventArgs e)
            {
                readTextBox.Text = String.Empty;
            }
            */

            string ReplaceCommonEscapeSequences(string s)
            {
                return s.Replace("\\n", "\n").Replace("\\r", "\r");
            }

            string InsertCommonEscapeSequences(string s)
            {
                return s.Replace("\n", "\\n").Replace("\r", "\\r");
            }        

    }
}

