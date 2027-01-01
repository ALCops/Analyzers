table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Counter; Integer) { }
    }
}

page 50100 MyPage
{
    SourceTable = MyTable;

    procedure [|Build|](No: Code[20]) Result: Record MyTable
    begin
        SetRange(Counter, GetCounter(Result.Get(No)));
    end;

    local procedure GetCounter(Found: Boolean): Integer
    begin
        if Found or Rec.IsEmpty() then
            exit(1);

        exit(2);
    end;
}
