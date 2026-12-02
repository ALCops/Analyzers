tableextension 50100 MyTableExt extends MyTable
{
    fields
    {
        field(50100; MyAddedField; Text[100])
        {
            [|Caption = 'My Added Field', Locked = true|];
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[100]) { }
        field(2; MyOption; Option)
        {
            OptionMembers = First,Second;
        }
    }
}
