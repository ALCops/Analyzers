// The key field is on the page, so it is not added a second time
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
                [|field("Primary Key"; Rec."Primary Key") { }|]
            }
        }
    }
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
