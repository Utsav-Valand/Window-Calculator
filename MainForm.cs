// MainForm.cs – Calculator UI and event handling
// All controls are created in code (no Designer file) for full transparency.
// State machine: _currentInput → operator pressed → _storedValue stored → = pressed → result shown.

using System;
using System.Drawing;
using System.Windows.Forms;

namespace Calculator
{
    public class MainForm : Form
    {
        // ─── State ────────────────────────────────────────────────────────────
        private string _currentInput  = "0"; // Number currently being typed
        private double _storedValue   = 0;   // First operand saved when operator is pressed
        private string _operator      = "";  // Pending operator (+, -, *, /)
        private bool   _newInput      = true; // True → next digit starts a fresh number

        // ─── Controls ─────────────────────────────────────────────────────────
        private TextBox _display = null!;

        // ─── Constructor ──────────────────────────────────────────────────────
        public MainForm()
        {
            InitializeComponents();

            // Enable keyboard input at the form level
            this.KeyPreview = true;
            this.KeyDown   += MainForm_KeyDown;
        }

        // ─── UI Builder ───────────────────────────────────────────────────────
        /// <summary>
        /// Creates and arranges all controls programmatically.
        /// Layout:
        ///   [Display]
        ///   [ 7 ][ 8 ][ 9 ][ / ]
        ///   [ 4 ][ 5 ][ 6 ][ * ]
        ///   [ 1 ][ 2 ][ 3 ][ - ]
        ///   [ C ][⌫ ][ 0 ][ + ]
        ///   [   .   ][  =     ]
        /// </summary>
        private void InitializeComponents()
        {
            // ── Form properties ───────────────────────────────────────────────
            this.Text            = "Calculator";
            this.Size            = new Size(340, 480);
            this.MinimumSize     = new Size(340, 480);
            this.MaximumSize     = new Size(340, 480); // Fixed size window
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.BackColor       = Color.FromArgb(30, 30, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Font            = new Font("Segoe UI", 10f, FontStyle.Regular);

            // ── Display TextBox ───────────────────────────────────────────────
            _display = new TextBox
            {
                Dock          = DockStyle.None,
                ReadOnly      = true,
                TextAlign     = HorizontalAlignment.Right,
                Text          = "0",
                Font          = new Font("Segoe UI", 22f, FontStyle.Regular),
                BackColor     = Color.FromArgb(20, 20, 20),
                ForeColor     = Color.White,
                BorderStyle   = BorderStyle.None,
                Multiline     = false,
                Bounds        = new Rectangle(10, 10, 304, 55),
                TabStop       = false,
            };
            this.Controls.Add(_display);

            // ── Button grid via TableLayoutPanel ──────────────────────────────
            var grid = new TableLayoutPanel
            {
                Bounds       = new Rectangle(10, 75, 304, 370),
                RowCount     = 5,
                ColumnCount  = 4,
                BackColor    = Color.FromArgb(30, 30, 30),
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None,
            };

            // Equal column widths
            for (int c = 0; c < 4; c++)
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            // Equal row heights
            for (int r = 0; r < 5; r++)
                grid.RowStyles.Add(new RowStyle(SizeType.Percent, 20f));

            this.Controls.Add(grid);

            // ── Button definitions: (label, row, col, colSpan, type) ──────────
            //   type: "digit" | "operator" | "action" | "equals"
            var buttons = new (string Label, int Row, int Col, int ColSpan, string BtnType)[]
            {
                ("7",  0, 0, 1, "digit"),    ("8",  0, 1, 1, "digit"),
                ("9",  0, 2, 1, "digit"),    ("/",  0, 3, 1, "operator"),
                ("4",  1, 0, 1, "digit"),    ("5",  1, 1, 1, "digit"),
                ("6",  1, 2, 1, "digit"),    ("*",  1, 3, 1, "operator"),
                ("1",  2, 0, 1, "digit"),    ("2",  2, 1, 1, "digit"),
                ("3",  2, 2, 1, "digit"),    ("-",  2, 3, 1, "operator"),
                ("C",  3, 0, 1, "action"),   ("⌫",  3, 1, 1, "action"),
                ("0",  3, 2, 1, "digit"),    ("+",  3, 3, 1, "operator"),
                (".",  4, 0, 2, "digit"),    ("=",  4, 2, 2, "equals"),
            };

            foreach (var (label, row, col, colSpan, btnType) in buttons)
            {
                var btn = CreateButton(label, btnType);
                grid.Controls.Add(btn, col, row);
                if (colSpan > 1)
                    grid.SetColumnSpan(btn, colSpan);
            }
        }

        // ─── Button Factory ───────────────────────────────────────────────────
        /// <summary>Creates a styled button and wires its Click event.</summary>
        private Button CreateButton(string label, string btnType)
        {
            // Colour scheme per button category
            Color backColor = btnType switch
            {
                "operator" => Color.FromArgb(255, 149, 0),   // Orange
                "equals"   => Color.FromArgb(10, 132, 255),  // Blue
                "action"   => Color.FromArgb(70, 70, 70),    // Dark grey
                _          => Color.FromArgb(50, 50, 50),    // Digit grey
            };

            var btn = new Button
            {
                Text      = label,
                Dock      = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                Margin    = new Padding(3),
                Cursor    = Cursors.Hand,
                TabStop   = false,
            };
            btn.FlatAppearance.BorderSize = 0;

            // Hover highlight effect
            btn.MouseEnter += (_, _) =>
                btn.BackColor = ControlPaint.Light(backColor, 0.15f);
            btn.MouseLeave += (_, _) =>
                btn.BackColor = backColor;

            btn.Click += (_, _) => HandleButtonClick(label);
            return btn;
        }

        // ─── Input Routing ────────────────────────────────────────────────────
        /// <summary>Routes a button label to the correct handler.</summary>
        private void HandleButtonClick(string label)
        {
            switch (label)
            {
                case "C":  HandleClear();          break;
                case "⌫":  HandleBackspace();      break;
                case "=":  HandleEquals();         break;
                case ".":  HandleDecimal();        break;
                case "+":
                case "-":
                case "*":
                case "/":  HandleOperator(label); break;
                default:   HandleDigit(label);    break; // 0–9
            }
        }

        // ─── Handlers ─────────────────────────────────────────────────────────

        /// <summary>Appends a digit to the current number on the display.</summary>
        private void HandleDigit(string digit)
        {
            if (_newInput)
            {
                // Start a fresh number — discard leading zero unless it stays "0"
                _currentInput = digit;
                _newInput     = false;
            }
            else
            {
                // Guard: don't allow a leading "0" before another digit (e.g. "007")
                if (_currentInput == "0" && digit != ".")
                    _currentInput = digit;
                else
                    _currentInput += digit;
            }
            UpdateDisplay(_currentInput);
        }

        /// <summary>Appends a decimal point if one isn't already present.</summary>
        private void HandleDecimal()
        {
            if (_newInput)
            {
                _currentInput = "0.";
                _newInput     = false;
            }
            else if (!_currentInput.Contains('.'))
            {
                _currentInput += ".";
            }
            UpdateDisplay(_currentInput);
        }

        /// <summary>Stores first operand and records the chosen operator.</summary>
        private void HandleOperator(string op)
        {
            // If an operator is already pending, evaluate first (chaining: 2 + 3 * …)
            if (_operator != "" && !_newInput)
                HandleEquals();

            if (double.TryParse(_currentInput, out double value))
                _storedValue = value;

            _operator = op;
            _newInput  = true; // Next digit starts the second operand
        }

        /// <summary>Evaluates the pending operation and shows the result.</summary>
        private void HandleEquals()
        {
            if (_operator == "")
                return; // Nothing to calculate yet

            if (!double.TryParse(_currentInput, out double currentVal))
                return;

            try
            {
                double result = CalculatorEngine.Calculate(_storedValue, currentVal, _operator);

                // Format: show integer result without decimal if whole number
                _currentInput = result % 1 == 0
                    ? ((long)result).ToString()
                    : result.ToString("G10");   // Up to 10 significant digits

                UpdateDisplay(_currentInput);
            }
            catch (DivideByZeroException)
            {
                UpdateDisplay("Error: Div/0");
                _currentInput = "0";
            }
            catch (Exception ex)
            {
                UpdateDisplay($"Error: {ex.Message}");
                _currentInput = "0";
            }
            finally
            {
                // After equals, next digit starts fresh
                _operator = "";
                _newInput  = true;
            }
        }

        /// <summary>Resets all state — equivalent to pressing AC.</summary>
        private void HandleClear()
        {
            _currentInput = "0";
            _storedValue  = 0;
            _operator     = "";
            _newInput     = true;
            UpdateDisplay("0");
        }

        /// <summary>Removes the last typed character (backspace).</summary>
        private void HandleBackspace()
        {
            // No backspace when displaying an error or a calculated result
            if (_newInput || _currentInput.StartsWith("Error"))
            {
                HandleClear();
                return;
            }

            if (_currentInput.Length > 1)
            {
                _currentInput = _currentInput[..^1]; // Remove last char
                // If only a minus sign remains after backspace, reset to "0"
                if (_currentInput == "-")
                    _currentInput = "0";
            }
            else
            {
                _currentInput = "0";
            }
            UpdateDisplay(_currentInput);
        }

        /// <summary>Updates the display textbox and scrolls to show rightmost digits.</summary>
        private void UpdateDisplay(string text)
        {
            _display.Text           = text;
            _display.SelectionStart = text.Length; // Cursor to end (for long numbers)
        }

        // ─── Keyboard Support ─────────────────────────────────────────────────
        /// <summary>
        /// Maps physical key presses to the same handlers used by button clicks.
        /// Supported: digits, operators, Enter (=), Escape (C), BackSpace.
        /// </summary>
        private void MainForm_KeyDown(object? sender, KeyEventArgs e)
        {
            // Keys.Enter and Keys.Return share the same integer value (13),
            // so we use if/else-if rather than a switch to avoid duplicate-label errors.
            var k = e.KeyCode;

            if      (k == Keys.D0 || k == Keys.NumPad0) HandleDigit("0");
            else if (k == Keys.D1 || k == Keys.NumPad1) HandleDigit("1");
            else if (k == Keys.D2 || k == Keys.NumPad2) HandleDigit("2");
            else if (k == Keys.D3 || k == Keys.NumPad3) HandleDigit("3");
            else if (k == Keys.D4 || k == Keys.NumPad4) HandleDigit("4");
            else if (k == Keys.D5 || k == Keys.NumPad5) HandleDigit("5");
            else if (k == Keys.D6 || k == Keys.NumPad6) HandleDigit("6");
            else if (k == Keys.D7 || k == Keys.NumPad7) HandleDigit("7");
            else if (k == Keys.D8 || k == Keys.NumPad8) HandleDigit("8");
            else if (k == Keys.D9 || k == Keys.NumPad9) HandleDigit("9");

            // Operators — also support keyboard symbols like Shift+= for '+'
            else if (k == Keys.Add    || (k == Keys.Oemplus  && e.Shift)) HandleOperator("+");
            else if (k == Keys.Subtract|| k == Keys.OemMinus)             HandleOperator("-");
            else if (k == Keys.Multiply|| (k == Keys.D8 && e.Shift))      HandleOperator("*");
            else if (k == Keys.Divide  || k == Keys.OemQuestion)          HandleOperator("/");

            else if (k == Keys.Decimal || k == Keys.OemPeriod) HandleDecimal();
            else if (k == Keys.Enter   || k == Keys.Return)    HandleEquals();   // same value, fine here
            else if (k == Keys.Back)                            HandleBackspace();
            else if (k == Keys.Escape)                          HandleClear();

            e.Handled = true; // Suppress system beep for handled keys
        }
    }
}
