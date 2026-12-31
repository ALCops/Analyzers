// Base page of the extension in the other fixture folder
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
                field(KeyAlias; Rec.Code) { }
            }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; Code; Code[20]) { }
        field(2; MyField; Integer) { }
    }

    keys
    {
        key(PK; Code) { }
    }
}
