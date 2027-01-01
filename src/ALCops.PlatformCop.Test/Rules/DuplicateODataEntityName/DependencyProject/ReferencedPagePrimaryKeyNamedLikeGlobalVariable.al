// Without implicit with, the bare name is the global variable, which the text of the source expression does not tell
#pragma implicitwith disable
page 50100 MyPage
{
    PageType = List;
    SourceTable = MyTable;

    layout
    {
        area(Content)
        {
            repeater(Lines)
            {
                field(KeyAlias; "Primary Key") { }
            }
        }
    }

    var
        "Primary Key": Code[20];
}

table 50100 MyTable
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        field(2; MyField; Integer) { }
    }

    keys
    {
        key(PK; "Primary Key") { }
    }
}
