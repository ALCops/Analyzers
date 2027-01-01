table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Counter; Integer) { }
    }
}

report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
        }
    }

    procedure [|Compute|](Input: Integer): Integer
    begin
        if Input = 1 then
            exit(10);

        MyDataItem.FieldError(MyDataItem."No.");
    end;
}
