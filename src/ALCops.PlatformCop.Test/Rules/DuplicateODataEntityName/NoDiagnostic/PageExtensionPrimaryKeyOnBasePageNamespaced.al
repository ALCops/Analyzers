// The base page shows the key field under another control name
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
                field(KeyAlias; Rec."Primary Key") { }
            }
        }
    }
}

pageextension 50100 MyPageExt extends MyPublisher.MyExtension.MyAppDomain.MyPage
{
    layout
    {
        addlast(Lines)
        {
            [|field(Primary_Key; Rec.MyField) { }|]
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
