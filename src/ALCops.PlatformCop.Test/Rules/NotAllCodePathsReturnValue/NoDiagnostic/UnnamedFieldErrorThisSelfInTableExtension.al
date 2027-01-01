table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Counter; Integer) { }
    }
}

tableextension 50101 MyTableExtension extends MyTable
{
    procedure [|Compute|](Input: Integer): Integer
    begin
        if Input = 1 then
            exit(10);

        this.FieldError(this."No.");
    end;
}
