table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Counter; Integer) { }
    }

    procedure MyProcedure()
    begin
    end;
}

codeunit 50100 MyCodeunit
{
    procedure [|BuildWithField|]() Results: array[2] of Record MyTable
    begin
        Results[1]."No." := 'A';
    end;

    procedure [|BuildWithVarArgument|](Txt: Text) Results: array[2] of Record MyTable
    begin
        Evaluate(Results[1].Counter, Txt);
    end;

    procedure [|BuildWithBuiltInMethod|](No: Code[20]) Results: array[2] of Record MyTable
    begin
        Results[1].Get(No);
    end;

    procedure [|BuildWithUserProcedure|]() Results: array[2] of Record MyTable
    begin
        Results[1].MyProcedure();
    end;
}
