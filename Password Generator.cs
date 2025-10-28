namespace Password_Generator;

public partial class PasswordGenerator : Form
{
    private string? _passwordLengthString = "";
    private int _passwordLengthValue;
    private bool _includeSymbols;
    private bool _includeNumbers;
    private bool _includeLowerCase;
    private bool _includeUpperCase;
    private bool _includeAmbiguousCharacters;
    private bool _excludeSimilarCharacters;

    public PasswordGenerator()
    {
        InitializeComponent();
        passwordLengthComboBox.SelectedIndex = 7;
        optionsCheckedListBox.SetItemChecked(0, true);
        optionsCheckedListBox.SetItemChecked(1, true);
        optionsCheckedListBox.SetItemChecked(2, true);
        optionsCheckedListBox.SetItemChecked(3, true);
        optionsCheckedListBox.SetItemChecked(4, true);
        optionsCheckedListBox.SetItemChecked(5, true);
    }

    private void GetPasswordLength()
    {
        try
        {
            _passwordLengthString = passwordLengthComboBox.SelectedItem.ToString();

            if (int.TryParse(_passwordLengthString, out var numValue))
            {
                _passwordLengthValue = numValue;
            }
            else
            {
                Console.WriteLine($@"Int32.TryParse could not parse '{_passwordLengthString}' to an int.");
            }
        }

        catch (Exception error)
        {
            Console.WriteLine(error.ToString());
        }
    }

    private void GetOptions()
    {
        try
        {
            if (optionsCheckedListBox.CheckedItems.Count == 0) return;
            _includeLowerCase = false;
            _includeSymbols = false;
            _includeNumbers = false;
            _includeUpperCase = false;
            _includeAmbiguousCharacters = false;
            _excludeSimilarCharacters = false;

            int i;
            for (i = 0; i <= (optionsCheckedListBox.Items.Count - 1); i++)
            {
                if (optionsCheckedListBox.GetItemChecked(i))
                {
                    switch (i)
                    {
                        case 0:
                            _includeLowerCase = true;
                            break;
                        case 1:
                            _includeUpperCase = true;
                            break;
                        case 2:
                            _includeSymbols = true;
                            break;
                        case 3:
                            _includeNumbers = true;
                            break;
                        case 4:
                            _includeAmbiguousCharacters = true;
                            break;
                        case 5:
                            _excludeSimilarCharacters = true;
                            break;
                    }
                }
            }
        }
        catch (Exception error)
        {
            Console.WriteLine(error.ToString());
        }
    }

    private void PasswordLengthCComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetPasswordLength();
    }

    private void GeneratePasswordButton_Click(object sender, EventArgs e)
    {
        try
        {
            generatedPasswordRichTextBox.Text = "";
            GetPasswordLength();
            GetOptions();
            GeneratePassword();
        }
        catch (Exception error)
        {
            Console.WriteLine(error.ToString());
        }
    }

    private void GeneratePassword()
    {
        try
        {
            var rnd = new Random();

            var passSymbols = new string[15];
            passSymbols[1] = "!";
            passSymbols[2] = "@";
            passSymbols[3] = "#";
            passSymbols[4] = "$";
            passSymbols[5] = "%";
            passSymbols[6] = "^";
            passSymbols[7] = "&";
            passSymbols[8] = "*";
            passSymbols[9] = "+";
            passSymbols[10] = "-";
            passSymbols[11] = "=";
            passSymbols[12] = "?";
            passSymbols[13] = @"\";
            passSymbols[14] = "/";

            var alphabet = new string[27];
            alphabet[1] = "a";
            alphabet[2] = "b";
            alphabet[3] = "c";
            alphabet[4] = "d";
            alphabet[5] = "e";
            alphabet[6] = "f";
            alphabet[7] = "g";
            alphabet[8] = "h";
            alphabet[9] = "i";
            alphabet[10] = "j";
            alphabet[11] = "k";
            alphabet[12] = "l";
            alphabet[13] = "m";
            alphabet[14] = "n";
            alphabet[15] = "o";
            alphabet[16] = "p";
            alphabet[17] = "q";
            alphabet[18] = "r";
            alphabet[19] = "s";
            alphabet[20] = "t";
            alphabet[21] = "u";
            alphabet[22] = "v";
            alphabet[23] = "w";
            alphabet[24] = "x";
            alphabet[25] = "y";
            alphabet[26] = "z";

            var passAmbiguousCharacters = new string[17];
            passAmbiguousCharacters[1] = "`";
            passAmbiguousCharacters[2] = "'";
            passAmbiguousCharacters[3] = "(";
            passAmbiguousCharacters[4] = ")";
            passAmbiguousCharacters[5] = ",";
            passAmbiguousCharacters[6] = ".";
            passAmbiguousCharacters[7] = ":";
            passAmbiguousCharacters[8] = ";";
            passAmbiguousCharacters[9] = "<";
            passAmbiguousCharacters[10] = ">";
            passAmbiguousCharacters[11] = "[";
            passAmbiguousCharacters[12] = "]";
            passAmbiguousCharacters[13] = "_";
            passAmbiguousCharacters[14] = "{";
            passAmbiguousCharacters[15] = "}";
            passAmbiguousCharacters[16] = "|";

            string nonShuffledPassword = "";
            int length = Convert.ToInt32(_passwordLengthValue);

            //Lowercase
            for (int i = 1; i <= length; i++)
            {
                var rndSelectSymbol = rnd.Next(1, 30);
                var rndSymbol = rnd.Next(1, 15);
                var rndNumber = rnd.Next(0, 10);
                var rndLowerCase = rnd.Next(1, 27);
                var rndUpperCase = rnd.Next(1, 3);
                var rndSelectAmbiguousCharacter = rnd.Next(1, 6);
                var rndAmbiguousCharacter = rnd.Next(1, 15);

                string tempSymbol = passSymbols[rndSymbol];
                string tempLowerCase = alphabet[rndLowerCase];
                string tempUpperCase = alphabet[rndLowerCase].ToUpper();
                string tempAmbiguousCharacter = passAmbiguousCharacters[rndAmbiguousCharacter];


                //Symbol 
                if (_includeSymbols && rndSelectSymbol <= 15)
                {
                    nonShuffledPassword += tempSymbol;

                    //similar
                    if (_excludeSimilarCharacters && nonShuffledPassword.Length >= 2)
                    {
                        var lastChar = nonShuffledPassword[^1];
                        var secondLastChar = nonShuffledPassword[^2];

                        if ((lastChar == '|' && secondLastChar == '1') ||
                            (lastChar == '1' && secondLastChar == '|') ||
                            (lastChar == '|' && secondLastChar == 'l') ||
                            (lastChar == 'l' && secondLastChar == '|') ||
                            (lastChar == 'l' && secondLastChar == '1') ||
                            (lastChar == '1' && secondLastChar == 'l') ||
                            (lastChar == 'L' && secondLastChar == 'l') ||
                            (lastChar == 'l' && secondLastChar == 'L') ||
                            (lastChar == 'I' && secondLastChar == 'i') ||
                            (lastChar == 'i' && secondLastChar == 'I') ||
                            (lastChar == 'o' && secondLastChar == 'O') ||
                            (lastChar == 'O' && secondLastChar == 'o') ||
                            (lastChar == '0' && secondLastChar == 'o') ||
                            (lastChar == 'o' && secondLastChar == '0') ||
                            (lastChar == '0' && secondLastChar == 'O') ||
                            (lastChar == 'O' && secondLastChar == '0'))
                        {
                            nonShuffledPassword = nonShuffledPassword.Remove(nonShuffledPassword.Length - 1, 1);

                            if (nonShuffledPassword.Length >= length)
                            {
                                break;
                            }
                        }
                    }

                    if (nonShuffledPassword.Length >= length)
                    {
                        break;
                    }
                }

                if (_includeSymbols && rndSelectSymbol > 15)
                {
                    i--;

                    if (nonShuffledPassword.Length >= length)
                    {
                        break;
                    }
                }

                //Number
                if (_includeNumbers)
                {
                    nonShuffledPassword += rndNumber;

                    //similar
                    if (_excludeSimilarCharacters && nonShuffledPassword.Length >= 2)
                    {
                        var lastChar = nonShuffledPassword[^1];
                        var secondLastChar = nonShuffledPassword[^2];

                        if ((lastChar == '|' && secondLastChar == '1') ||
                            (lastChar == '1' && secondLastChar == '|') ||
                            (lastChar == '|' && secondLastChar == 'l') ||
                            (lastChar == 'l' && secondLastChar == '|') ||
                            (lastChar == 'l' && secondLastChar == '1') ||
                            (lastChar == '1' && secondLastChar == 'l') ||
                            (lastChar == 'L' && secondLastChar == 'l') ||
                            (lastChar == 'l' && secondLastChar == 'L') ||
                            (lastChar == 'I' && secondLastChar == 'i') ||
                            (lastChar == 'i' && secondLastChar == 'I') ||
                            (lastChar == 'o' && secondLastChar == 'O') ||
                            (lastChar == 'O' && secondLastChar == 'o') ||
                            (lastChar == '0' && secondLastChar == 'o') ||
                            (lastChar == 'o' && secondLastChar == '0') ||
                            (lastChar == '0' && secondLastChar == 'O') ||
                            (lastChar == 'O' && secondLastChar == '0'))
                        {
                            nonShuffledPassword = nonShuffledPassword.Remove(nonShuffledPassword.Length - 1, 1);

                            if (nonShuffledPassword.Length >= length)
                            {
                                break;
                            }
                        }
                    }

                    if (nonShuffledPassword.Length >= length)
                    {
                        break;
                    }
                }

                //lowercase
                if (_includeLowerCase)
                {
                    nonShuffledPassword += tempLowerCase;

                    //similar
                    if (_excludeSimilarCharacters && nonShuffledPassword.Length >= 2)
                    {
                        var lastChar = nonShuffledPassword[^1];
                        var secondLastChar = nonShuffledPassword[^2];

                        if ((lastChar == '|' && secondLastChar == '1') ||
                            (lastChar == '1' && secondLastChar == '|') ||
                            (lastChar == '|' && secondLastChar == 'l') ||
                            (lastChar == 'l' && secondLastChar == '|') ||
                            (lastChar == 'l' && secondLastChar == '1') ||
                            (lastChar == '1' && secondLastChar == 'l') ||
                            (lastChar == 'L' && secondLastChar == 'l') ||
                            (lastChar == 'l' && secondLastChar == 'L') ||
                            (lastChar == 'I' && secondLastChar == 'i') ||
                            (lastChar == 'i' && secondLastChar == 'I') ||
                            (lastChar == 'o' && secondLastChar == 'O') ||
                            (lastChar == 'O' && secondLastChar == 'o') ||
                            (lastChar == '0' && secondLastChar == 'o') ||
                            (lastChar == 'o' && secondLastChar == '0') ||
                            (lastChar == '0' && secondLastChar == 'O') ||
                            (lastChar == 'O' && secondLastChar == '0'))
                        {
                            nonShuffledPassword = nonShuffledPassword.Remove(nonShuffledPassword.Length - 1, 1);

                            if (nonShuffledPassword.Length >= length)
                            {
                                break;
                            }
                        }
                    }

                    if (nonShuffledPassword.Length >= length)
                    {
                        break;
                    }
                }

                //Upper Case
                if (_includeUpperCase && rndUpperCase == 2)
                {
                    nonShuffledPassword += tempUpperCase;

                    //similar
                    if (_excludeSimilarCharacters && nonShuffledPassword.Length >= 2)
                    {
                        var lastChar = nonShuffledPassword[^1];
                        var secondLastChar = nonShuffledPassword[^2];

                        if ((lastChar == '|' && secondLastChar == '1') ||
                            (lastChar == '1' && secondLastChar == '|') ||
                            (lastChar == '|' && secondLastChar == 'l') ||
                            (lastChar == 'l' && secondLastChar == '|') ||
                            (lastChar == 'l' && secondLastChar == '1') ||
                            (lastChar == '1' && secondLastChar == 'l') ||
                            (lastChar == 'L' && secondLastChar == 'l') ||
                            (lastChar == 'l' && secondLastChar == 'L') ||
                            (lastChar == 'I' && secondLastChar == 'i') ||
                            (lastChar == 'i' && secondLastChar == 'I') ||
                            (lastChar == 'o' && secondLastChar == 'O') ||
                            (lastChar == 'O' && secondLastChar == 'o') ||
                            (lastChar == '0' && secondLastChar == 'o') ||
                            (lastChar == 'o' && secondLastChar == '0') ||
                            (lastChar == '0' && secondLastChar == 'O') ||
                            (lastChar == 'O' && secondLastChar == '0'))
                        {
                            nonShuffledPassword = nonShuffledPassword.Remove(nonShuffledPassword.Length - 1, 1);

                            if (nonShuffledPassword.Length >= length)
                            {
                                break;
                            }
                        }
                    }

                    if (nonShuffledPassword.Length >= length)
                    {
                        break;
                    }
                }

                if (_includeUpperCase && rndUpperCase != 2)
                {
                    i--;

                    if (nonShuffledPassword.Length >= length)
                    {
                        break;
                    }
                }

                //Ambiguous
                if (_includeAmbiguousCharacters && rndSelectAmbiguousCharacter >= 2)
                {
                    nonShuffledPassword += tempAmbiguousCharacter;

                    //similar
                    if (_excludeSimilarCharacters && nonShuffledPassword.Length >= 2)
                    {
                        var lastChar = nonShuffledPassword[^1];
                        var secondLastChar = nonShuffledPassword[^2];


                        if ((lastChar == '|' && secondLastChar == '1') ||
                            (lastChar == '1' && secondLastChar == '|') ||
                            (lastChar == '|' && secondLastChar == 'l') ||
                            (lastChar == 'l' && secondLastChar == '|') ||
                            (lastChar == 'l' && secondLastChar == '1') ||
                            (lastChar == '1' && secondLastChar == 'l') ||
                            (lastChar == 'L' && secondLastChar == 'l') ||
                            (lastChar == 'l' && secondLastChar == 'L') ||
                            (lastChar == 'I' && secondLastChar == 'i') ||
                            (lastChar == 'i' && secondLastChar == 'I') ||
                            (lastChar == 'o' && secondLastChar == 'O') ||
                            (lastChar == 'O' && secondLastChar == 'o') ||
                            (lastChar == '0' && secondLastChar == 'o') ||
                            (lastChar == 'o' && secondLastChar == '0') ||
                            (lastChar == '0' && secondLastChar == 'O') ||
                            (lastChar == 'O' && secondLastChar == '0'))
                        {
                            nonShuffledPassword = nonShuffledPassword.Remove(nonShuffledPassword.Length - 1, 1);

                            if (nonShuffledPassword.Length >= length)
                            {
                                break;
                            }
                        }
                    }

                    if (nonShuffledPassword.Length >= length)
                    {
                        break;
                    }
                }

                if (_includeAmbiguousCharacters && rndSelectAmbiguousCharacter < 2)
                {
                    i--;

                    if (nonShuffledPassword.Length >= length)
                    {
                        break;
                    }
                }
            }

            ShufflePassword(nonShuffledPassword);
        }
        catch (Exception error)
        {
            Console.WriteLine(error.ToString());
        }
    }

    private void ShufflePassword(string passwordToShuffle)
    {
        try
        {
            var array = passwordToShuffle.ToCharArray();
            var rng = new Random();
            var n = array.Length;
            while (n > 1)
            {
                n--;
                var k = rng.Next(n + 1);
                if (array != null) (array[k], array[n]) = (array[n], array[k]);
            }

            var password = new string(array);

            generatedPasswordRichTextBox.Text = password;
        }
        catch (Exception error)
        {
            Console.WriteLine(error.ToString());
        }
    }
}