codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyJsonObject: JsonObject;
        [|Mode|]: Option "None","Allow deletion",Match;
    begin
        MyJsonObject.Add('mode', Mode);
    end;
}
