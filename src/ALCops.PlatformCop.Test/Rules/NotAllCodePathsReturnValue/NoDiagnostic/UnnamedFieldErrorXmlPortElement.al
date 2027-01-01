table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Counter; Integer) { }
    }
}

xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
            }
        }
    }

    procedure [|Compute|](Input: Integer): Integer
    begin
        if Input = 1 then
            exit(10);

        MyElement.FieldError(MyElement."No.");
    end;
}
