// A sibling extension shows the key field under another control name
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
                field(MyField; Rec.MyField) { }
            }
        }
    }
}

pageextension 50100 MyPageExt extends MyPage
{
    layout
    {
        addlast(Lines)
        {
            [|field(Primary_Key; Rec.MyField) { }|]
        }
    }
}

pageextension 50101 SiblingExt extends MyPage
{
    layout
    {
        addlast(Lines)
        {
            field(KeyAlias; Rec."Primary Key") { }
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
