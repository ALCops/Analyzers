table 50100 First
{
    fields
    {
        field(1; Name; Text[50]) { }
    }

    procedure SetValue(NewValue: Text[50])
    begin
    end;
}

table 50101 Second
{
    fields
    {
        field(1; name; Text[50]) { }
    }

    procedure setvalue(NewValue: Text[50])
    begin
    end;
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        FirstRecord: Record First;
        SecondRecord: Record Second;
    begin
        FirstRecord.SetRange([|name|]);
        FirstRecord.SetFilter([|name|], '');
        FirstRecord.SetCurrentKey([|name|]);
        FirstRecord.SetLoadFields([|name|]);
        FirstRecord.Validate([|name|]);
        FirstRecord.TestField([|name|]);
        if FirstRecord.FieldNo([|name|]) = SecondRecord.FieldNo(name) then;
        if FirstRecord.FieldCaption([|name|]) = SecondRecord.FieldCaption(name) then;
        FirstRecord.FieldError([|name|]);
        FirstRecord.ModifyAll([|name|], '');
        SecondRecord.SetRange(name);
    end;
}
