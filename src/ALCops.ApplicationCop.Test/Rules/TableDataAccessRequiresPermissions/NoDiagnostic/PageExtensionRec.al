pageextension 50001 MyPageExtension extends MyPage
{
    trigger OnOpenPage()
    begin
        [|Rec.FindFirst();|]
        [|Rec.Insert();|]
        [|Rec.Modify();|]
        [|Rec.Delete();|]
    end;
}

page 50000 MyPage
{
    SourceTable = MyTable;
}

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
