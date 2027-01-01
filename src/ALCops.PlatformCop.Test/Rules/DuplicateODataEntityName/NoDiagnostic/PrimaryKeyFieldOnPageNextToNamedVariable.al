// The key field is on the page, so it is not added a second time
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
                [|field("Primary Key"; Rec."Primary Key") { }|]
                field(OtherKey; OtherRec."Primary Key") { }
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
