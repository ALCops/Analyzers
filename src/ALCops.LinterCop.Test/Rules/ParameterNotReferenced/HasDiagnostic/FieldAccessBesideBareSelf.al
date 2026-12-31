table 50100 MyTable
{
    fields
    {
        field(1; "No."; Integer) { }
        field(2; Name; Text[100]) { }
    }

    procedure MyProcedure([|Name: Text|]): Text
    begin
        Modify();
        exit(Rec.Name);
    end;
}
