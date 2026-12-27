import json,os,subprocess,urllib.request,urllib.error
USERS='http://127.0.0.1:5253';BOOKS='http://127.0.0.1:5252';GATE='http://127.0.0.1:5254'
def req(base,path,method='GET',data=None,jwt=None):
    headers={}
    if jwt:headers['Authorization']=jwt
    if data is not None:headers['Content-Type']='application/json';data=json.dumps(data).encode()
    obj=urllib.request.Request(base+path,data=data,headers=headers,method=method)
    try:
        r=urllib.request.urlopen(obj,timeout=15);raw=r.read();return r.status,json.loads(raw) if raw and 'json' in r.headers.get('Content-Type','') else raw.decode(errors='replace')
    except urllib.error.HTTPError as e:return e.code,e.read().decode(errors='replace')
def expect(code,actual,label):assert code==actual,(label,'expected',code,'got',actual)
user={'userName':'ms_final_test','password':'Test12345!'}
expect(204,req(GATE,'/api/books')[0],'anonymous gateway books (empty database)')
expect(401,req(BOOKS,'/api/books/1')[0],'protected GET')
expect(401,req(GATE,'/api/books/1')[0],'protected gateway GET')
expect(200,req(GATE,'/api/users/register','POST',user)[0],'gateway register')
status,original=req(GATE,'/api/Token','POST',user)
expect(200,status,'gateway token')
jwt=original.get('jwt',original.get('Jwt'));refresh=original.get('refreshToken',original.get('RefreshToken'))
assert jwt and refresh,'JWT response missing fields'
expect(403,req(BOOKS,'/api/books','POST',{'title':'no rights'},jwt)[0],'regular user cannot create book')
expect(403,req(GATE,'/api/books','POST',{'title':'no rights'},jwt)[0],'regular user cannot create book via gateway')
expect(204,req(BOOKS,'/api/books/1',jwt=jwt)[0],'authenticated GET (empty DB)')
status,renewed=req(GATE,'/api/RefreshToken','POST',{'jwt':jwt,'refreshToken':refresh})
expect(200,status,'refresh token')
newjwt=renewed.get('jwt',renewed.get('Jwt'));newrefresh=renewed.get('refreshToken',renewed.get('RefreshToken'))
assert newjwt and newrefresh and newrefresh!=refresh,'refresh token not rotated'
expect(401,req(GATE,'/api/RefreshToken','POST',{'jwt':jwt,'refreshToken':refresh})[0],'old refresh token replay')
expect(200,req(GATE,'/api/RefreshToken','POST',{'jwt':newjwt,'refreshToken':newrefresh})[0],'refreshed token reuse')
# Promote the account using the project-maintained admin command, get a fresh token.
env=dict(os.environ,LIBRARY_ADMIN_USER='ms_final_test')
subprocess.run(['dotnet','run','--no-build','-c','Release','--project','Users.API','--no-launch-profile','--','--make-admin'],env=env,check=True,timeout=50)
status,admin=req(USERS,'/api/Token','POST',user);expect(200,status,'admin token')
adminjwt=admin.get('jwt',admin.get('Jwt'))
expect(200,req(GATE,'/api/users',jwt=adminjwt)[0],'admin user listing via Gateway')
# Admin has permission to execute POST: invalid model yields 400 rather than 403.
expect(400,req(GATE,'/api/books','POST',{'title':''},adminjwt)[0],'admin book POST reaches validation')
print('PASS: gateway, register, JWT, protected GET, user/Admin authz, refresh rotation and replay rejection')
