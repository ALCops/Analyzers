// A field of another record does not put the key field of the page's own record on the page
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
                [|field("Primary Key"; this.OtherRec."Primary Key") { }|]
            }
        }
    }

    var
        OtherRec: Record MyTable;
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
