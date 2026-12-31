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
        FirstRecord.SetRange([|Name|]);
        FirstRecord.SetFilter([|Name|], '');
        FirstRecord.SetCurrentKey([|Name|]);
        FirstRecord.SetLoadFields([|Name|]);
        FirstRecord.Validate([|Name|]);
        FirstRecord.TestField([|Name|]);
        if FirstRecord.FieldNo([|Name|]) = SecondRecord.FieldNo(Name) then;
        if FirstRecord.FieldCaption([|Name|]) = SecondRecord.FieldCaption(Name) then;
        FirstRecord.FieldError([|Name|]);
        FirstRecord.ModifyAll([|Name|], '');
        SecondRecord.SetRange(Name);
    end;
}
