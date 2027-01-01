// A field of another record does not put the key field of the page's own record on the page
namespace MyPublisher.MyExtension.MyAppDomain;

page 50100 MyPage
{
    PageType = List;
    SourceTable = MyPublisher.MyExtension.MyAppDomain.MyTable;

    layout
    {
        area(Content)
        {
            repeater(Lines)
            {
                [|field("Primary Key"; OtherRec."Primary Key") { }|]
            }
        }
    }

    var
        OtherRec: Record MyPublisher.MyExtension.MyAppDomain.MyTable;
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
