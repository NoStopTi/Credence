Remove-Item -Recurse "CustomerEmployeeAC.Api/bin","CustomerEmployeeAC.Api/obj" -ErrorAction SilentlyContinue

#copy whole folder
$keySSH = "C:\Users\adm02\.ssh\id_ed25519"
$hostVps = "root@nostopti.vps-kinghost.net"

$command_1 = @"
rm -rf /home/marcus/dev/CustomerEmployeeAC.Api.homo.old
mv /home/marcus/dev/CustomerEmployeeAC.Api.homo /home/marcus/dev/CustomerEmployeeAC.Api.homo.old
"@

$command_2 = @"
docker stop app-ce-homo
docker rm app-ce-homo
docker rmi customeremployeeacapi-ce-app-homo
cd /home/marcus/dev/CustomerEmployeeAC.Api.homo
docker compose -f docker-compose-homo.yaml up -d
"@

ssh -i $keySSH $hostVps $command_1

scp -i $keySSH -r "C:\Users\adm02\Desktop\Projects\CustomerEmployeeAC\CustomerEmployeeAC.Api" "$($hostVps):/home/marcus/dev/CustomerEmployeeAC.Api.homo"

ssh -i $keySSH $hostVps $command_2



