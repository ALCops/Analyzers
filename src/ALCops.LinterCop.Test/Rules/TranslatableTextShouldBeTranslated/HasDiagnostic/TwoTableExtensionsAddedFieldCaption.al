tableextension 50100 MyFirstTableExt extends MyTable
{
    fields
    {
        field(50100; MyFirstAddedField; Text[100])
        {
            [|Caption = 'My First Added Field'|];
        }
    }
}

tableextension 50101 MySecondTableExt extends MyTable
{
    fields
    {
        field(50101; MySecondAddedField; Text[100])
        {
            [|Caption = 'My Second Added Field'|];
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[100]) { }
    }
}
