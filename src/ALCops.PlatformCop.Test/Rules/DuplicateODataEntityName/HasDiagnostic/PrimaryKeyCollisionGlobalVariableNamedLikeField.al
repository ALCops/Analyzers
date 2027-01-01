// Without implicit with, the bare name is the global variable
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
                [|field(Primary_Key; "Primary Key") { }|]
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
