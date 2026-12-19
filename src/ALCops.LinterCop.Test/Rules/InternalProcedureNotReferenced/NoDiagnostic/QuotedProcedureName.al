page 50100 MyPage
{
    SourceTable = MyTable;

    layout
    {
        area(Content)
        {
            field(Name; Rec."My Procedure"()) { }
            field(Name2; Rec."My Procedure2"()) { }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    internal procedure [|"My Procedure2"|](): Text
    begin
    end;
}

tableextension 50100 MyTableExtension extends MyTable
{
    internal procedure [|"My Procedure"|](): Text
    begin
    end;
}
